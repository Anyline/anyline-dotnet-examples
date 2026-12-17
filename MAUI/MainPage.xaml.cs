using Anyline.Examples.MAUI.Models;

namespace Anyline.Examples.MAUI;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        // License key is loaded from the generated LicenseKey.cs file
        // (ideally, securely fetched from your back-end server, a secret manager/provider, or obfuscated in the final app)
        var licenseKey = LicenseKey.Value;

        // Initializes the Anyline SDK natively in each platform and gets the result of the initialization back
        var isAnylineInitialized = AnylineSDKService.SetupWithLicenseKey(licenseKey, out var licenseErrorMessage);

        if (isAnylineInitialized)
        {
            // Load and present Anyline's tech capabilities list
            foreach (var group in AnylineScanModes.GetAnylineScanModesGroupedList())
            {
                slScanModes.Children.Add(new BoxView
                    { Color = Colors.White, HeightRequest = 0.5, Margin = new Thickness(0, 10) });
                slScanModes.Children.Add(new Label
                {
                    Text = group.Name, TextColor = Colors.White, FontSize = 20, FontAttributes = FontAttributes.Bold,
                    HorizontalTextAlignment = TextAlignment.Center, Margin = 7
                });
                foreach (var scanMode in group)
                {
                    var btScan = new Button
                    {
                        Text = scanMode.Name, BackgroundColor = Color.FromArgb("32ADFF"), TextColor = Colors.White,
                        Padding = 15, Margin = 10
                    };
                    btScan.Clicked += BtScan_Clicked;
                    btScan.CommandParameter = scanMode;
                    slScanModes.Children.Add(btScan);
                }
            }
        }
        else
        {
            // If the Anyline SDK initialization failed, prevent the use of the SDK
            slScanModes.Add(new Label
            {
                Text = licenseErrorMessage, FontSize = 14, TextColor = Colors.White,
                HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center
            });
        }

        ShowAnylineSDKVersion();
    }

    private async void BtScan_Clicked(object sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: AnylineScanMode scanMode } btScan)
        {
            return;
        }

        try
        {
            btScan.IsEnabled = false;
            await Navigation.PushAsync(new MyScanningWithAnylinePage(scanMode));
        }
        catch (Exception ex)
        {
            // An exception escaping an async void event handler would crash the app
            System.Diagnostics.Debug.WriteLine($"Could not open the scan page: {ex}");
        }
        finally
        {
            btScan.IsEnabled = true;
        }
    }

    private void ShowAnylineSDKVersion()
    {
        slScanModes.Children.Add(new Label
        {
            Text = $"Anyline Native SDK Version: {AnylineSDKService.GetSDKVersion()}", FontSize = 10, Margin = 10,
            TextColor = Colors.White
        });
        slScanModes.Children.Add(new Label
        {
            Text = $"Anyline Plugin Version: {AnylineSDKService.GetPluginVersion()}", FontSize = 10, Margin = 10,
            TextColor = Colors.White
        });
        slScanModes.Children.Add(new Label
            { Text = $"App build: {GetAppVersion()}", FontSize = 10, Margin = 10, TextColor = Colors.White });
    }

    private static string GetAppVersion() => typeof(MainPage).Assembly.GetName().Version?.ToString();
}