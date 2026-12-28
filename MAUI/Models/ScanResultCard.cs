using Anyline.Examples.MAUI.Helpers;
using Anyline.SDK.NET.Common;
using Anyline.SDK.NET.Common.Result;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Anyline.Examples.MAUI.Models;

/// <summary>
/// The results of one scan as a card on the main page: the scan mode, the cutout image of the first result
/// and the results as JSON. A composite delivers one result per plugin.
/// You can ignore this file for your project.
/// </summary>
public sealed class ScanResultCard(ScanResult[] scanResults, AnylineScanMode scanMode)
{
    // The card keeps the exported results only (images as base64 JPEG), so the images of the scan are released.
    // Encoded images stay in memory: quality 50 keeps them small enough for the list of results.
    public ExportedScanResult[] ExportedScanResults { get; } =
    [
        .. scanResults.Select(scanResult => scanResult.ToExportedScanResult(
            new ExportedScanResultImageContainer { Encoded = new ExportedScanResultImageContainerEncoded() },
            new ExportedScanResultImageParameters { Format = ExportedScanResultImageFormat.Jpg, Quality = 50 }))
    ];

    public AnylineScanMode ScanMode { get; } = scanMode;

    public string Title => ExportedScanResults.Length > 1
        ? $"{ScanMode.Name} ({ExportedScanResults.Length})"
        : ScanMode.Name;

    public string Json { get; } = string.Join("\n", scanResults.Select(scanResult =>
        JToken.Parse(scanResult.PluginResult.ToJson()).ToString(Formatting.Indented)));

    public ImageSource CutoutImage => ExportedScanResults.Length > 0
        ? ExportedScanResults[0].GetImageSource(images => images.CutoutImage)
        : null;
}
