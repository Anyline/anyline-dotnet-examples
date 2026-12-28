using Anyline.SDK.NET.Common.Config;
using Anyline.SDK.NET.iOS;
using UIKit;

namespace Anyline.Examples.MAUI.Handlers;

/// <summary>
/// The iOS part of the handler: the native view is a container that holds the Anyline ALScanView.
/// </summary>
internal partial class AnylineScanningViewHandler
{
    private ALScanView _scanView;

    // The ALScanView needs its configuration when it is created, so MAUI gets a container to lay out
    protected override UIView CreatePlatformView() => new();

    protected override void ConnectHandler(UIView platformView)
    {
        base.ConnectHandler(platformView);

        try
        {
            // This is the main initialization method that will create our use case depending on the JSON configuration.
            _scanView = ALScanViewFactory.WithJSONString(VirtualView.ScanViewConfiguration.ToJson(), out var error);

            if (error != null || _scanView == null)
            {
                VirtualView.OnError?.Invoke($"Could not create the scan view: {error?.LocalizedDescription}");
                return;
            }

            _scanView.SetScanResultListener(VirtualView.OnResult);

            if (VirtualView.BarcodeOverlayListener != null)
            {
                _scanView.EnableBarcodeOverlays(VirtualView.BarcodeOverlayListener);
            }

            // Pin the scan view to the edges of the container, so it follows the MAUI layout and rotation
            _scanView.TranslatesAutoresizingMaskIntoConstraints = false;
            platformView.AddSubview(_scanView);
            NSLayoutConstraint.ActivateConstraints(
            [
                _scanView.LeadingAnchor.ConstraintEqualTo(platformView.LeadingAnchor),
                _scanView.TrailingAnchor.ConstraintEqualTo(platformView.TrailingAnchor),
                _scanView.TopAnchor.ConstraintEqualTo(platformView.TopAnchor),
                _scanView.BottomAnchor.ConstraintEqualTo(platformView.BottomAnchor)
            ]);

            _scanView.StartCamera();

            // Start scanning!
            platformView.BeginInvokeOnMainThread(StartAnylineScanner);
        }
        catch (Exception e)
        {
            VirtualView.OnError?.Invoke($"Could not create the scan view: {e.Message}");
        }
    }

    private void StartAnylineScanner()
    {
        // The handler was disconnected before this ran: the page has left, so there is nothing to start or report
        if (_scanView == null)
        {
            return;
        }

        var success = _scanView.ViewPlugin.StartWithError(out var error);
        if (!success)
        {
            VirtualView.OnError?.Invoke($"Could not start scanning: {error?.LocalizedDescription}");
        }
    }

    protected override void DisconnectHandler(UIView platformView)
    {
        _scanView?.ViewPlugin.Stop();

        // Remove the view before disposing it: a disposed NSObject must not receive further calls
        _scanView?.RemoveFromSuperview();
        _scanView?.Dispose();
        _scanView = null;

        base.DisconnectHandler(platformView);
    }
}
