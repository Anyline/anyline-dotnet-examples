using Anyline.Examples.MAUI.Helpers;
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
    private IDispatcherTimer _lastResultTimer;
    private int _resultCount;

    /// <summary>
    /// The constructor initializes a new "AnylineScanningView" (which is rendered natively in Android and iOS),
    /// and provides a "myResultAction", which will be called once the scanning process is successfully completed.
    /// </summary>
    /// <param name="scanMode">Object containing the Name of the ScanMode and the JSON config file path (used for initializing the ScanView).</param>
    /// <param name="onResults">Receives the scan results; this example shows them on the main page.</param>
    public MyScanningWithAnylinePage(AnylineScanMode scanMode, Action<ScanResult[]> onResults)
    {
        InitializeComponent();
        Title = scanMode.Name;

        Action<ScanResult[]> myResultAction = results => DoSomethingWithResult(results, scanMode, onResults);

        Action<string> myErrorAction = error =>
        {
            System.Diagnostics.Debug.WriteLine(error);
            Dispatcher.Dispatch(() => _ = ShowErrorAsync(error));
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

        var scanViewConfig = scanMode.ScanViewConfig;
        if (scanViewConfig == null)
        {
            myErrorAction("Could not load the scan configuration");
            return;
        }

        _anylineScanningView = new AnylineScanningView(scanViewConfig, myResultAction, myErrorAction, barcodeOverlayListener);

        gridContent.Add(_anylineScanningView);
    }

    /// <summary>
    /// This method is called inside the Action, used to process the Scan Results.
    /// </summary>
    /// <param name="scanResults">The scan results, translated into common ScanResult from the native platform.</param>
    /// <param name="scanMode">Object containing the Name of the ScanMode and the JSON config file path (used for re-initializing the ScanView page).</param>
    /// <param name="onResults">Receives the scan results.</param>
    private void DoSomethingWithResult(ScanResult[] scanResults, AnylineScanMode scanMode, Action<ScanResult[]> onResults)
    {
        onResults?.Invoke(scanResults);

        // A config that stops on the first result is done: go back to the page that shows the results
        if (!scanMode.ScanViewConfig.IsContinuous())
        {
            Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(300), () => _ = CloseAsync());
        }
        else if (!scanMode.ApplyBarcodeOverlays && scanResults.Length > 0)
        {
            // Continuous scanning stays on this page: show the last result for a moment
            ShowLastResult(scanResults[^1]);
        }
    }

    private void ShowLastResult(ScanResult scanResult)
    {
        _resultCount++;
        var cutoutImage = scanResult.CutoutImageMemoryStream.Value.ToArray();
        imgLastResult.Source = ImageSource.FromStream(() => new MemoryStream(cutoutImage));
        lblLastResult.Text = $"Result {_resultCount}";
        bdLastResult.IsVisible = true;

        // A new result restarts the 2 seconds
        if (_lastResultTimer == null)
        {
            _lastResultTimer = Dispatcher.CreateTimer();
            _lastResultTimer.Interval = TimeSpan.FromSeconds(2);
            _lastResultTimer.IsRepeating = false;
            _lastResultTimer.Tick += (_, _) => bdLastResult.IsVisible = false;
        }

        _lastResultTimer.Stop();
        _lastResultTimer.Start();
    }

    private async Task CloseAsync()
    {
        try
        {
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            // The caller does not await this task, so an exception must not escape it
            System.Diagnostics.Debug.WriteLine($"Could not close the scan page: {ex}");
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

    private async Task ShowErrorAsync(string error)
    {
        try
        {
            await DisplayAlertAsync("Scanning error", error, "OK");
        }
        catch (Exception ex)
        {
            // The caller does not await this task, so an exception must not escape it
            System.Diagnostics.Debug.WriteLine($"Could not show the error: {ex}");
        }
    }

    protected override void OnDisappearing()
    {
        // Stop the scanner as soon as the page leaves, instead of when MAUI disconnects the handler later.
        // This page never appears again: a single result or back navigation closes it.
        // A page that can reappear must reconnect the handler, for example by adding a new AnylineScanningView.
        _anylineScanningView?.Handler?.DisconnectHandler();
        _lastResultTimer?.Stop();
        base.OnDisappearing();
    }
}