using Anyline.SDK.NET.Common.Config;

namespace Anyline.Examples.MAUI.Helpers;

/// <summary>
/// Loads an Anyline configuration and reads the settings the app needs from it.
/// </summary>
internal static class ScanViewConfigurationHelper
{
    /// <summary>
    /// Loads a configuration from a JSON file in the app package (a MauiAsset).
    /// </summary>
    /// <param name="assetPath">The path of the JSON file in the app package, for example "Configs/id_config_mrz.json".</param>
    /// <returns>The configuration, or null when the file cannot be read or parsed.</returns>
    public static ScanViewConfiguration Load(string assetPath)
    {
        try
        {
            using var stream = FileSystem.OpenAppPackageFileAsync(assetPath).GetAwaiter().GetResult();
            using var reader = new StreamReader(stream);

            return ScanViewConfiguration.FromJson(reader.ReadToEnd());
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Could not load {assetPath}: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// True when the configuration keeps scanning after a result ("cancelOnResult": false).
    /// </summary>
    public static bool IsContinuous(this ScanViewConfiguration scanViewConfiguration) =>
        scanViewConfiguration?.ViewPluginConfig?.PluginConfig?.CancelOnResult == false;
}
