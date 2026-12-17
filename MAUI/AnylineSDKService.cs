namespace Anyline.Examples.MAUI;

/// <summary>
/// This class is responsible for the Initialization of the Anyline SDK.
/// </summary>
public static partial class AnylineSDKService
{
    /// <summary>
    /// This method is implemented inside the Android and iOS platforms via partial classes: AnylineSDKService.Android and AnylineSDKService.iOS.
    /// </summary>
    /// <param name="licenseKey">Your Anyline License Key created for your Bundle IDs.</param>
    /// <param name="licenseErrorMessage">Contains the error message when the SDK initialization fails.</param>
    /// <returns>True when the Anyline SDK is successfully initialized, False otherwise.</returns>
    public static partial bool SetupWithLicenseKey(string licenseKey, out string licenseErrorMessage);
}