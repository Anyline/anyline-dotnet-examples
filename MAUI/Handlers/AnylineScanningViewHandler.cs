#if ANDROID
using PlatformView = IO.Anyline2.View.ScanView;
#elif IOS
using PlatformView = UIKit.UIView;
#endif
using Anyline.Examples.MAUI.Views;
using Microsoft.Maui.Handlers;

namespace Anyline.Examples.MAUI.Handlers;

/// <summary>
/// Connects the cross-platform AnylineScanningView to the native Anyline ScanView.
/// The platform parts are in Platforms/Android/Handlers and Platforms/iOS/Handlers.
/// </summary>
internal partial class AnylineScanningViewHandler() : ViewHandler<AnylineScanningView, PlatformView>(Mapper)
{
    /// <summary>
    /// The view has no bindable properties of its own, so it only maps the properties every view has.
    /// </summary>
    private static readonly IPropertyMapper<AnylineScanningView, AnylineScanningViewHandler> Mapper =
        new PropertyMapper<AnylineScanningView, AnylineScanningViewHandler>(ViewMapper);
}
