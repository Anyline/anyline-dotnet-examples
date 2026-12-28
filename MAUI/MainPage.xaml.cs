using Anyline.Examples.MAUI.Helpers;
using Anyline.Examples.MAUI.Models;
using Anyline.Examples.MAUI.Models.BarcodeOverlays;
using Anyline.Examples.MAUI.Views;
using Anyline.SDK.NET.Common;

namespace Anyline.Examples.MAUI;

/// <summary>
/// The main page: a scan runs fullscreen (on its own page) or embedded in this page, and the results are
/// listed below. The scan view itself is the AnylineScanningView, in both cases.
/// </summary>
public partial class MainPage : ContentPage
{
    private bool _embedded;
    private AnylineScanningView _embeddedScanningView;

    public MainPage()
    {
        InitializeComponent();
        configBrowser.ConfigSelected += (_, scanMode) => OnConfigSelected(scanMode);
        resultList.CardSelected += async (_, card) => await OpenResultsAsync(card);
        resultList.StopRequested += (_, _) => StopEmbeddedScan();

        // License key is loaded from the generated LicenseKey.cs file
        // (ideally, securely fetched from your back-end server, a secret manager/provider, or obfuscated in the final app)
        // Initializes the Anyline SDK natively in each platform and gets the result of the initialization back
        if (AnylineSDKService.SetupWithLicenseKey(LicenseKey.Value, out var licenseErrorMessage))
        {
            configBrowser.SetGroups(AnylineScanModes.GetAnylineScanModesGroupedList());
        }
        else
        {
            // If the Anyline SDK initialization failed, prevent the use of the SDK
            resultList.ShowMessage(licenseErrorMessage);
        }

        UpdateScanMode();
    }

    private void OnConfigSelected(AnylineScanMode scanMode)
    {
        if (_embedded)
        {
            StartEmbeddedScan(scanMode);
        }
        else
        {
            _ = OpenScanPageAsync(scanMode);
        }
    }

    private async Task OpenScanPageAsync(AnylineScanMode scanMode)
    {
        try
        {
            // Fullscreen: the scan page reports its results here and closes after a single result
            await Navigation.PushAsync(new MyScanningWithAnylinePage(scanMode,
                results => Dispatcher.Dispatch(() => AddResults(results, scanMode))));
        }
        catch (Exception ex)
        {
            // The caller does not await this task, so an exception must not escape it
            System.Diagnostics.Debug.WriteLine($"Could not open the scan page: {ex}");
        }
    }

    private void StartEmbeddedScan(AnylineScanMode scanMode)
    {
        StopEmbeddedScan();

        // The same view as on the fullscreen scan page; only the layout around it differs
        _embeddedScanningView = new AnylineScanningView(scanMode.ScanViewConfig,
            results => Dispatcher.Dispatch(() =>
            {
                AddResults(results, scanMode);

                // A config that stops on the first result is done: free the camera
                if (!scanMode.ScanViewConfig.IsContinuous())
                {
                    StopEmbeddedScan();
                }
            }),
            error => Dispatcher.Dispatch(() => _ = ShowAlertAsync("Scanning error", error)),
            scanMode.ApplyBarcodeOverlays ? new CommonBarcodeOverlayListenerImpl() : null);

        gridScanView.Add(_embeddedScanningView);
        SetScanning(true);
    }

    private void StopEmbeddedScan()
    {
        if (_embeddedScanningView != null)
        {
            var scanningView = _embeddedScanningView;
            _embeddedScanningView = null;

            // Remove the view while its handler is still connected: removing it needs its native view, and a
            // view without a handler throws "MauiContext should have been set on parent". Then stop the
            // scanner, as the fullscreen page does in OnDisappearing, unless .NET MAUI already disconnected it.
            gridScanView.Remove(scanningView);
            scanningView.Handler?.DisconnectHandler();
        }

        SetScanning(false);
    }

    protected override void OnDisappearing()
    {
        // Free the camera when another page opens (a result or the fullscreen scan page)
        StopEmbeddedScan();
        base.OnDisappearing();
    }

    private void AddResults(ScanResult[] scanResults, AnylineScanMode scanMode)
    {
        // With barcode overlays, the overlays show the barcodes; a card per result would slow them down
        if (scanMode.ApplyBarcodeOverlays)
        {
            return;
        }

        // One card per scan: a composite reports the results of all its plugins together
        resultList.Add(new ScanResultCard(scanResults, scanMode));
    }

    private void SetScanning(bool scanning)
    {
        configBrowser.IsCollapsed = scanning;
        resultList.IsScanning = scanning;
    }

    private void UpdateScanMode()
    {
        // The toolbar shows the current mode; tapping it switches to the other one
        tbScanMode.Text = _embedded ? "Mode: Embedded" : "Mode: Fullscreen";
        tbScanMode.IconImageSource = _embedded ? "ic_mode_embedded.png" : "ic_mode_fullscreen.png";
        // Replace the rows rather than change a height: changing the height of an existing row does not
        // always lay the grid out again
        gridMain.RowDefinitions = new RowDefinitionCollection(
            new RowDefinition(GridLength.Auto),
            new RowDefinition(_embedded ? new GridLength(2, GridUnitType.Star) : new GridLength(0)),
            new RowDefinition(GridLength.Star));
    }

    private void TbScanMode_Clicked(object sender, EventArgs e)
    {
        StopEmbeddedScan();
        _embedded = !_embedded;
        UpdateScanMode();
    }

    private void TbInfo_Clicked(object sender, EventArgs e) =>
        _ = ShowAlertAsync("Info",
            $"Plugin version: {AnylineSDKService.GetPluginVersion()}\n" +
            $"SDK version: {AnylineSDKService.GetSDKVersion()}\n" +
            $"App build: {typeof(MainPage).Assembly.GetName().Version}");

    private async Task ShowAlertAsync(string title, string message)
    {
        try
        {
            await DisplayAlertAsync(title, message, "OK");
        }
        catch (Exception ex)
        {
            // The caller does not await this task, so an exception must not escape it
            System.Diagnostics.Debug.WriteLine($"Could not show the alert: {ex}");
        }
    }

    private async Task OpenResultsAsync(ScanResultCard card)
    {
        try
        {
            await Navigation.PushAsync(new ResultsPage(card.ExportedScanResults, card.ScanMode));
        }
        catch (Exception ex)
        {
            // The event handler is async void, so an exception must not escape it
            System.Diagnostics.Debug.WriteLine($"Could not open the results: {ex}");
        }
    }
}
