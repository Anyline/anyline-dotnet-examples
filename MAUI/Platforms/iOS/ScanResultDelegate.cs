using Anyline.SDK.NET.iOS;
using Foundation;

namespace Anyline.Examples.MAUI;

/// <summary>
/// This is the delegate class that implements the ResultReceived callback for the ScanPlugin
/// </summary>
public sealed class ScanResultDelegate(Action<object> resultsAction)
    : ALScanPluginDelegate, IALViewPluginCompositeDelegate
{
    public override void ResultReceived(ALScanPlugin scanPlugin, ALScanResult scanResult) =>
        resultsAction?.Invoke(new[] { scanResult.ToCommon() });

    [Export("viewPluginComposite:allResultsReceived:")]
    public void AllResultsReceived(ALViewPluginComposite viewPluginComposite, ALScanResult[] scanResults)
    {
        var results = new SDK.NET.Common.ScanResult[scanResults.Length];
        for (var i = 0; i < scanResults.Length; i++)
        {
            results[i] = scanResults[i].ToCommon();
        }

        resultsAction?.Invoke(results);
    }
}