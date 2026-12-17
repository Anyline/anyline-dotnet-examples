using Anyline.Examples.MAUI.Views;
using Anyline.SDK.NET.iOS;
using Foundation;
using Microsoft.Maui.Controls.Handlers.Compatibility;
using UIKit;

namespace Anyline.Examples.MAUI.CustomRenderers;

/// <summary>
/// This class is responsible for rendering the Anyline ScanView natively.
/// </summary>
internal class AnylineScanningViewRenderer : ViewRenderer
{
    private ALScanView _scanView;
    private ScanResultDelegate _resultDelegate;

    public override void WillMoveToWindow(UIWindow window)
    {
        base.WillMoveToWindow(window);
        if (window != null)
        {
            InitializeAnylineScanView();
        }
        else
        {
            DisposeAnyline();
        }
    }

    private void InitializeAnylineScanView()
    {
        if (Element is not AnylineScanningView scanningView)
        {
            return;
        }

        try
        {
            // Obtain the JSON config file path, defined in the MAUI level.
            var jsonConfigFilePath = scanningView.ScanMode.JSONConfigPath.Replace(".json", "");

            var configPath = NSBundle.MainBundle.PathForResource(jsonConfigFilePath, "json");

            _resultDelegate = new ScanResultDelegate(scanningView.OnResult);

            // This is the main initialization method that will create our use case depending on the JSON configuration.
            _scanView = ALScanViewFactory.WithConfigFilePath(configPath, _resultDelegate, out var error);

            if (error != null || _scanView == null)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Could not create the scan view: {error?.LocalizedDescription}");
                return;
            }


            if (scanningView.ScanMode.ApplyBarcodeOverlays)
            {
                _scanView.EnableBarcodeOverlays(scanningView.BarcodeOverlayListener);
            }

            Add(_scanView);

            _scanView.StartCamera();
        }
        catch (Exception e)
        {
            System.Diagnostics.Debug.WriteLine("EXCEPTION: " + e.Message);
        }
    }

    /// <summary>
    /// This method is called after the _scanView is added.
    /// </summary>
    /// <param name="uiview">The _scanView itself</param>
    public override void SubviewAdded(UIView uiview)
    {
        base.SubviewAdded(uiview);

        if (_scanView == null || Superview == null)
        {
            return;
        }

        // To allow rotation, pin the edge of the scan view to the parent view:
        _scanView.TranslatesAutoresizingMaskIntoConstraints = false;

        _scanView.LeadingAnchor.ConstraintEqualTo(Superview.LeadingAnchor).Active = true;
        _scanView.TrailingAnchor.ConstraintEqualTo(Superview.TrailingAnchor).Active = true;
        _scanView.TopAnchor.ConstraintEqualTo(Superview.SafeAreaLayoutGuide.TopAnchor).Active = true;
        _scanView.BottomAnchor.ConstraintEqualTo(Superview.BottomAnchor).Active = true;

        // Start scanning!
        BeginInvokeOnMainThread(StartAnylineScanner);
    }

    private void StartAnylineScanner()
    {
        if (_scanView == null)
        {
            System.Diagnostics.Debug.WriteLine("ScanView is null and could not be started");
            return;
        }

        var success = _scanView.ViewPlugin.StartWithError(out var error);
        if (!success)
        {
            if (error != null)
            {
                System.Diagnostics.Debug.WriteLine(error.DebugDescription);
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("error is null");
            }
        }
    }

    private void DisposeAnyline()
    {
        _scanView?.ViewPlugin.Stop();

        // Remove the view before disposing it: a disposed NSObject must not receive further calls
        _scanView?.RemoveFromSuperview();
        _scanView?.Dispose();
        _scanView = null;
    }
}