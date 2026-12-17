using Android.Content;
using Android.Runtime;
using Android.Util;
using Android.Widget;
using Anyline.Examples.MAUI.Views;
using IO.Anyline2;
using IO.Anyline2.View;
using Microsoft.Maui.Controls.Handlers.Compatibility;
using IO.Anyline2.Viewplugin.AR.UiFeedback;

namespace Anyline.Examples.MAUI.CustomRenderers;

/// <summary>
/// This class is responsible for rendering the Anyline ScanView natively.
/// </summary>
internal class AnylineScanningViewRenderer(Context context)
    : ViewRenderer(context), IEvent
{
    private bool _initialized;
    private ScanView _scanView;

    protected override void OnAttachedToWindow()
    {
        base.OnAttachedToWindow();
        if (Element is AnylineScanningView scanningView)
        {
            scanningView.OnDisappearing = DisposeAnyline;
        }

        InitializeAnyline();
    }

    private void InitializeAnyline()
    {
        if (_initialized)
        {
            return;
        }

        _scanView = new ScanView(Context);
        AddView(_scanView, new LayoutParams(LayoutParams.MatchParent, LayoutParams.MatchParent));
        _scanView.SetOnScanViewLoaded(new ScanViewLoadHandler(this, Element, _scanView));
        _initialized = true;
    }

    private sealed class ScanViewLoadHandler(AnylineScanningViewRenderer parent, View element, ScanView scanView)
        : Java.Lang.Object, IEvent
    {
        void IEvent.EventReceived(Java.Lang.Object args)
        {
            var scanViewLoadResult = (ScanViewLoadResult)args;
            if (scanViewLoadResult is ScanViewLoadResult.Succeeded && element is AnylineScanningView scanningView)
            {
                // Obtain the JSON config file path from the "AnylineScanningView", defined in the MAUI level.
                var jsonConfigFilePath = scanningView.ScanMode.JSONConfigPath.Replace(".json", "") + ".json";

                // This is the main initialization method that will create our use case depending on the JSON configuration.
                try
                {
                    scanView.Init(jsonConfigFilePath);
                    scanView.ScanViewPlugin.ResultReceived = parent;
                    scanView.ScanViewPlugin.ResultsReceived = parent;
                    scanView.ScanViewPlugin.UiFeedbackInfoReceived = new UIFeedbackLogger();
                    scanView.Start();

                    if (scanningView.ScanMode.ApplyBarcodeOverlays)
                    {
                        scanView.ScanViewPlugin.ActiveScanViewPlugin[0]
                            .EnableBarcodeOverlays(scanningView.BarcodeOverlayListener);
                    }
                }
                catch (Exception e)
                {
                    // show error
                    Toast.MakeText(scanView.Context, e.ToString(), ToastLength.Long).Show();
                    Log.Debug("AnylineScanningViewRenderer - Android", e.ToString());
                }
            }
            else if (scanViewLoadResult is ScanViewLoadResult.Failed { ErrorMessage: not null } failed)
            {
                // show error
                Toast.MakeText(scanView.Context, failed.ErrorMessage, ToastLength.Long).Show();
                Log.Debug("AnylineScanningViewRenderer - Android", failed.ErrorMessage);
            }
        }
    }

    /// <summary>
    /// This method is called when a scan result is found.
    /// Since the native Java type is generic, we translated the type of the parameter to ScanResult due to Xamarin.Android generic binding limitations.
    /// </summary>
    /// <param name="data">The scan result</param>
    public void EventReceived(Java.Lang.Object data)
    {
        if (data == null || Element is not AnylineScanningView scanningView)
        {
            return;
        }

        Anyline.SDK.NET.Common.ScanResult[] scanResults;
        if (data is ScanResult javaScanResult)
        {
            scanResults = [javaScanResult.ToCommon()];
        }
        else if (data is JavaList javaScanResults)
        {
            scanResults = new Anyline.SDK.NET.Common.ScanResult[javaScanResults.Size()];
            for (var i = 0; i < javaScanResults.Size(); i++)
            {
                scanResults[i] = ((ScanResult)javaScanResults.Get(i)).ToCommon();
            }
        }
        else
        {
            return;
        }

        // Android only: the lazy image streams read the native frame through the Java result, so load them
        // in this callback, as the native Android examples do. Continuous mode skips it to avoid encoding every result.
        if (!scanningView.ScanMode.IsContinuous())
        {
            foreach (var scanResult in scanResults)
            {
                _ = scanResult.ImageMemoryStream.Value;
                _ = scanResult.CutoutImageMemoryStream.Value;
                _ = scanResult.FaceImageMemoryStream.Value;
            }
        }

        scanningView.OnResult?.Invoke(scanResults);
    }

    private sealed class UIFeedbackLogger : Java.Lang.Object, IEvent
    {
        void IEvent.EventReceived(Java.Lang.Object data)
        {
            var json = (Org.Json.JSONObject)data;
            var messageArray = json.OptJSONArray("messages");
            if (messageArray != null)
            {
                for (var i = 0; i < messageArray.Length(); i++)
                {
                    var msgEntry = UIFeedbackOverlayInfoEntry.FromJson((Org.Json.JSONObject)messageArray.Get(i));
                    if (Equals(msgEntry.GetLevel(), UIFeedbackOverlayInfoEntry.Level.Info))
                    {
                        Log.Info("AnylineScanningViewRenderer - Android", "UIFeedbackInfo: " + msgEntry.Message);
                    }
                    else if (Equals(msgEntry.GetLevel(), UIFeedbackOverlayInfoEntry.Level.Warning))
                    {
                        Log.Warn("AnylineScanningViewRenderer - Android", "UIFeedbackWarn: " + msgEntry.Message);
                    }
                    else if (Equals(msgEntry.GetLevel(), UIFeedbackOverlayInfoEntry.Level.Error))
                    {
                        Log.Error("AnylineScanningViewRenderer - Android", "UIFeedbackError: " + msgEntry.Message);
                    }
                }
            }
        }
    }

    #region Teardown

    protected override void OnDetachedFromWindow()
    {
        DisposeAnyline();
        base.OnDetachedFromWindow();
    }

    private void DisposeAnyline()
    {
        if (_scanView != null)
        {
            if (_scanView.IsInitialized)
            {
                _scanView.Stop();
            }

            _scanView.Dispose();
            _scanView = null;
        }

        _initialized = false;
        RemoveAllViews();
    }

    #endregion
}