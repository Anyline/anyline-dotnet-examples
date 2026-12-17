namespace Anyline.Examples.MAUI;

public static partial class AnylineSDKService
{
    public static partial bool SetupWithLicenseKey(string licenseKey, out string licenseErrorMessage)
    {
        SDK.NET.iOS.AnylineSDK.SetupWithLicenseKey(licenseKey, out var licenseError);

        if (licenseError == null)
        {
            licenseErrorMessage = null;
            return true;
        }

        licenseErrorMessage = licenseError.LocalizedDescription;
        return false;
    }

    public static string GetPluginVersion() => SDK.NET.iOS.AnylineSDK.GetPluginVersion().ToString();

    public static string GetSDKVersion() => SDK.NET.iOS.AnylineSDK.VersionNumber;
}