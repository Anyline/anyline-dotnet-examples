using Anyline.Examples.MAUI.Views;
using Anyline.SDK.NET.Common.Config;
using IO.Anyline2;
using IO.Anyline2.View;

namespace Anyline.Examples.MAUI.Handlers;

/// <summary>
/// The Android part of the handler: the native view is the Anyline ScanView itself.
/// </summary>
internal partial class AnylineScanningViewHandler
{
    private ScanViewLoadHandler _scanViewLoadHandler;

    protected override ScanView CreatePlatformView() => new(Context);

    protected override void ConnectHandler(ScanView platformView)
    {
        base.ConnectHandler(platformView);

        // The ScanView can only be initialized once it has loaded
        _scanViewLoadHandler = new ScanViewLoadHandler(VirtualView, platformView);
        platformView.SetOnScanViewLoaded(_scanViewLoadHandler);
    }

    protected override void DisconnectHandler(ScanView platformView)
    {
        // The ScanView can finish loading after the page has left; it must not start the camera then
        if (_scanViewLoadHandler != null)
        {
            _scanViewLoadHandler.IsDisconnected = true;
            _scanViewLoadHandler = null;
        }

        if (platformView.IsInitialized)
        {
            platformView.Stop();
        }

        base.DisconnectHandler(platformView);
    }

    private sealed class ScanViewLoadHandler(AnylineScanningView scanningView, ScanView scanView)
        : Java.Lang.Object, IEvent
    {
        public bool IsDisconnected { get; set; }

        void IEvent.EventReceived(Java.Lang.Object p0)
        {
            if (IsDisconnected)
            {
                return;
            }

            var scanViewLoadResult = (ScanViewLoadResult)p0;
            if (scanViewLoadResult is ScanViewLoadResult.Succeeded)
            {
                // This is the main initialization method that will create our use case depending on the JSON configuration.
                try
                {
                    var scanViewConfiguration = scanningView.ScanViewConfiguration;
                    scanView.Init(new Org.Json.JSONObject(scanViewConfiguration.ToJson()));

                    scanView.SetScanResultListener(scanningView.OnResult);
                    scanView.Start();

                    if (scanningView.BarcodeOverlayListener != null)
                    {
                        scanView.ScanViewPlugin.ActiveScanViewPlugin[0]
                            .EnableBarcodeOverlays(scanningView.BarcodeOverlayListener);
                    }
                }
                catch (Exception e)
                {
                    scanningView.OnError?.Invoke($"Could not start scanning: {e.Message}");
                }
            }
            else if (scanViewLoadResult is ScanViewLoadResult.Failed { ErrorMessage: not null } failed)
            {
                scanningView.OnError?.Invoke(failed.ErrorMessage);
            }
        }
    }
}
