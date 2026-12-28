using IO.Anyline2;
using IO.Anyline2.Init;

namespace Anyline.Examples.MAUI;

public static partial class AnylineSDKService
{
    public static partial bool SetupWithLicenseKey(string licenseKey, out string licenseErrorMessage)
    {
        try
        {
            AnylineSdk.Init(
                // The SDK keeps this context for the lifetime of the app, so pass the application context
                Android.App.Application.Context,
                new SdkInitializationConfig(
                    new SdkInitializationParameters(licenseKey),
                    SdkInitializationStrategy.SyncManual.Instance)
            );
            licenseErrorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            licenseErrorMessage = ex.Message;
            return false;
        }
    }
    // tag::versions[] The documentation leaves these out: only the example shows the versions

    public static string GetPluginVersion() => AnylineSdk.GetPluginVersion().ToString();

    public static string GetSDKVersion() => AT.Nineyards.Anyline.BuildConfig.VersionName;
    // end::versions[]
}