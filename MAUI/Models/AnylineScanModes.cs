using Anyline.Examples.MAUI.Helpers;
using Anyline.SDK.NET.Common.Config;

namespace Anyline.Examples.MAUI.Models;

/// <summary>
/// This class is only used to display the list of Anyline's Technical Capabilities on the Main Screen.
/// The configs are the JSON files in Resources/Raw/Configs, listed in ConfigFiles
/// (AnylineScanModes.Configs.g.cs).
/// You can ignore this file for your project.
/// </summary>
public static partial class AnylineScanModes
{
    private const string Barcode = "Barcode";
    private const string IdentityDocuments = "Identity Documents";
    private const string Vehicle = "Vehicle";
    private const string MeterReading = "Meter Reading";
    private const string Others = "Others";
    private const string MultiPlugin = "Multi-Plugin";

    // The groups, in the order the main page shows them
    private static readonly string[] GroupOrder = [Barcode, IdentityDocuments, Vehicle, MeterReading, Others, MultiPlugin];

    public static List<AnylineScanModeGroup> GetAnylineScanModesGroupedList()
    {
        var scanModes = ConfigFiles
            .Select(fileName => new AnylineScanMode(LabelFromFileName(fileName), fileName))
            .ToList();

        return GroupOrder
            .Select(group => new AnylineScanModeGroup(group, scanModes
                .Where(scanMode => GroupOf(scanMode.ScanViewConfig) == group)
                // Configs of the same plugin side by side, the shortest name (the base config) first
                .OrderBy(scanMode => PluginIdOf(scanMode.ScanViewConfig), StringComparer.OrdinalIgnoreCase)
                .ThenBy(scanMode => scanMode.Name.Length)
                .ThenBy(scanMode => scanMode.Name, StringComparer.Ordinal)
                .ToList()))
            .Where(group => group.Count > 0)
            .ToList();
    }

    /// <summary>
    /// The id of the plugin, or of the composite (workflow), that a config sets up.
    /// </summary>
    private static string PluginIdOf(ScanViewConfiguration scanViewConfig) =>
        scanViewConfig?.ViewPluginConfig?.PluginConfig?.Id ?? scanViewConfig?.ViewPluginCompositeConfig?.Id ?? string.Empty;

    /// <summary>
    /// The label of a config file: "&lt;category&gt;_config_&lt;name&gt;.json" becomes "&lt;name&gt;", because
    /// the group already shows the category. Other names only lose "_config". Underscores become spaces.
    /// </summary>
    private static string LabelFromFileName(string fileName)
    {
        const string separator = "_config_";
        var name = Path.GetFileNameWithoutExtension(fileName);
        var index = name.IndexOf(separator, StringComparison.Ordinal);
        name = index >= 0 ? name[(index + separator.Length)..] : name.Replace("_config", "");
        return name.Replace('_', ' ');
    }

    /// <summary>
    /// The group of a config, by the plugin config it sets. A config that cannot be loaded goes to "Others".
    /// </summary>
    private static string GroupOf(ScanViewConfiguration scanViewConfig)
    {
        if (scanViewConfig?.ViewPluginCompositeConfig != null)
        {
            return MultiPlugin;
        }

        var pluginConfig = scanViewConfig?.ViewPluginConfig?.PluginConfig;
        if (pluginConfig == null)
        {
            return Others;
        }

        if (pluginConfig.BarcodeConfig != null)
        {
            return Barcode;
        }

        if (pluginConfig.MrzConfig != null ||
            pluginConfig.UniversalIdConfig != null ||
            pluginConfig.JapaneseLandingPermissionConfig != null)
        {
            return IdentityDocuments;
        }

        if (pluginConfig.LicensePlateConfig != null ||
            pluginConfig.VinConfig != null ||
            pluginConfig.VehicleRegistrationCertificateConfig != null ||
            pluginConfig.OdometerConfig != null ||
            pluginConfig.TinConfig != null ||
            pluginConfig.TireSizeConfig != null ||
            pluginConfig.TireMakeConfig != null ||
            pluginConfig.CommercialTireIdConfig != null)
        {
            return Vehicle;
        }

        return pluginConfig.MeterConfig != null ? MeterReading : Others;
    }

    /// <summary>
    /// True for the barcode overlay configs: a barcode plugin whose id has an "overlay" part.
    /// </summary>
    internal static bool UsesBarcodeOverlays(ScanViewConfiguration scanViewConfig)
    {
        var pluginConfig = scanViewConfig?.ViewPluginConfig?.PluginConfig;
        return pluginConfig?.BarcodeConfig != null &&
               pluginConfig.Id?.Split('_').Any(part => part.Equals("overlay", StringComparison.OrdinalIgnoreCase)) == true;
    }
}

public class AnylineScanModeGroup(string name, List<AnylineScanMode> scanModes) : List<AnylineScanMode>(scanModes)
{
    public string Name { get; } = name;
}

public class AnylineScanMode(
    string name,
    string jsonConfigPath,
    string configsPath = "Configs/")
{
    public readonly string Name = name;

    private readonly Lazy<ScanViewConfiguration> _scanViewConfig =
        new(() => ScanViewConfigurationHelper.Load(configsPath + jsonConfigPath));

    /// <summary>
    /// The configuration loaded from the JSON file, or null when the file cannot be read or parsed.
    /// </summary>
    public ScanViewConfiguration ScanViewConfig => _scanViewConfig.Value;

    /// <summary>
    /// True when the scan page enables the barcode overlays for this configuration.
    /// </summary>
    public bool ApplyBarcodeOverlays => AnylineScanModes.UsesBarcodeOverlays(ScanViewConfig);
}
