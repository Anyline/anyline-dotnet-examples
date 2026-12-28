using Anyline.SDK.NET.Common;
using Anyline.SDK.NET.Common.Config;
using Anyline.SDK.NET.Common.ScanView.BarcodeOverlays;

namespace Anyline.Examples.MAUI.Views;

/// <summary>
/// This View is shown natively in each platform by the AnylineScanningViewHandler.
/// The scanning results are received in the 'OnResult' action.
/// </summary>
internal class AnylineScanningView : View
{
    public ScanViewConfiguration ScanViewConfiguration { get; }
    public Action<ScanResult[]> OnResult { get; }
    public Action<string> OnError { get; }
    public ICommonBarcodeOverlayListener BarcodeOverlayListener { get; }

    /// <summary>
    /// Holds the information necessary for the ScanView Initialization and Result processing.
    /// </summary>
    /// <param name="scanViewConfiguration">The Anyline configuration that defines the use case.</param>
    /// <param name="onResultAction">The Action that should be called once the results are available.</param>
    /// <param name="onErrorAction">The Action that is called when the scan view cannot be created or started, or null.</param>
    /// <param name="barcodeOverlayListener">The ICommonBarcodeOverlayListener that enables the barcode overlays, or null to disable them.</param>
    public AnylineScanningView(ScanViewConfiguration scanViewConfiguration,
        Action<ScanResult[]> onResultAction,
        Action<string> onErrorAction = null,
        ICommonBarcodeOverlayListener barcodeOverlayListener = null)
    {
        ScanViewConfiguration = scanViewConfiguration;
        OnResult = onResultAction;
        OnError = onErrorAction;
        BarcodeOverlayListener = barcodeOverlayListener;
        BackgroundColor = Color.FromArgb("00000000");
    }
}
