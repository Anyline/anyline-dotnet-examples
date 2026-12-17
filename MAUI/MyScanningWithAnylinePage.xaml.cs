using Anyline.Examples.MAUI.Models;
using Anyline.Examples.MAUI.Models.BarcodeOverlays;
using Anyline.Examples.MAUI.Views;
using Anyline.SDK.NET.Common;

namespace Anyline.Examples.MAUI;

/// <summary>
/// This is your app's page where Anyline will be integrated.
/// </summary>
public partial class MyScanningWithAnylinePage : ContentPage
{
    private readonly AnylineScanningView _anylineScanningView;

    /// <summary>
    /// The constructor initializes a new "AnylineScanningView" (which is rendered natively in Android and iOS),
    /// and provides a "myResultAction", which will be called once the scanning process is successfully completed.
    /// </summary>
    /// <param name="scanMode">Object containing the Name of the ScanMode and the JSON config file path (used for initializing the ScanView).</param>
    public MyScanningWithAnylinePage(AnylineScanMode scanMode)
    {
        InitializeComponent();
        Title = scanMode.Name;
        Action<object> myResultAction = r =>
        {
            var results = r as ScanResult[];
            DoSomethingWithResult(results, scanMode);
        };

        CommonBarcodeOverlayListenerImpl barcodeOverlayListener = null;
        if (scanMode.ApplyBarcodeOverlays)
        {
            barcodeOverlayListener = new CommonBarcodeOverlayListenerImpl();

            ToolbarItems.Add(new ToolbarItem
            {
                Text = "View Selected",
                Command = new Command(() =>
                {
                    var selectedBarcodes = barcodeOverlayListener.GetSelectedBarcodes();
                    if (selectedBarcodes.Count > 0)
                    {
                        ShowResultsPage(() => new ResultsPage([.. selectedBarcodes], scanMode));
                    }
                })
            });
        }

        _anylineScanningView = new AnylineScanningView(scanMode, myResultAction, barcodeOverlayListener);

        gridContent.Add(_anylineScanningView);
    }

    /// <summary>
    /// This method is called inside the Action, used to process the Scan Results.
    /// </summary>
    /// <param name="scanResults">The scan results, translated into common ScanResult from the native platform.</param>
    /// <param name="scanMode">Object containing the Name of the ScanMode and the JSON config file path (used for re-initializing the ScanView page).</param>
    private void DoSomethingWithResult(ScanResult[] scanResults, AnylineScanMode scanMode)
    {
        if (!scanMode.IsContinuous())
        {
            ShowResultsPage(() => new ResultsPage(scanResults, scanMode));
        }
    }

    /// <summary>
    /// Replaces this page with the results page, so that going back from the results returns to the main page.
    /// </summary>
    /// <param name="createResultsPage">Creates the results page on the main thread.</param>
    private void ShowResultsPage(Func<Page> createResultsPage)
    {
        Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(300),
            () => _ = ReplaceWithResultsPageAsync(createResultsPage));
    }

    private async Task ReplaceWithResultsPageAsync(Func<Page> createResultsPage)
    {
        try
        {
            Navigation.InsertPageBefore(createResultsPage(), Navigation.NavigationStack[^1]);
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            // The caller does not await this task, so an exception must not escape it
            System.Diagnostics.Debug.WriteLine($"Could not show the results: {ex}");
        }
    }

    protected override void OnDisappearing()
    {
        _anylineScanningView.OnDisappearing?.Invoke();
        base.OnDisappearing();
    }
}