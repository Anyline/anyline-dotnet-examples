using Anyline.SDK.NET.Common.Result;

namespace Anyline.Examples.MAUI.Helpers;

/// <summary>
/// Loads the images of an exported scan result, whether they were exported encoded or saved.
/// </summary>
internal static class ExportedScanResultHelper
{
    /// <summary>
    /// Returns one image of the exported result, for example <c>images => images.CutoutImage</c>,
    /// or null when the result has no such image.
    /// </summary>
    public static ImageSource GetImageSource(this ExportedScanResult exportedScanResult,
        Func<ExportedScanResultImages, string> selectImage)
    {
        var imageContainer = exportedScanResult.ImageContainer;

        // Encoded: the image itself, as a base64 string
        if (imageContainer?.Encoded?.Images is { } encodedImages && selectImage(encodedImages) is { } base64)
        {
            return ImageSource.FromStream(() => new MemoryStream(Convert.FromBase64String(base64)));
        }

        // Saved: the file name of the image, in the folder of Saved.Path
        if (imageContainer?.Saved is { Images: { } savedImages } saved && selectImage(savedImages) is { } fileName)
        {
            return ImageSource.FromFile(saved.Path + fileName);
        }

        return null;
    }
}
