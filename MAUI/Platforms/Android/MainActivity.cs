using Android.App;
using Android.Content.PM;

namespace Anyline.Examples.MAUI;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, EnableOnBackInvokedCallback = false,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode |
                           ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity;