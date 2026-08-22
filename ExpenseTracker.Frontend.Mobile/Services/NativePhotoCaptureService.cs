using ExpenseTracker.Frontend.UI.Services;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Graphics.Platform;
using Microsoft.Maui.Media;

namespace ExpenseTracker.Frontend.Mobile.Services;

// Backs ScanImageModal's optional native capture hook with MAUI's MediaPicker, which launches
// the OS's own camera app and handles the Android/iOS/MacCatalyst/Windows permission prompts
// internally -- no platform-specific permission code needed here.
public class NativePhotoCaptureService : INativePhotoCaptureService
{
    private const string ImageContentType = "image/jpeg";
    private const float MaxDimension = 1000;

    public async Task<IBrowserFile?> CapturePhotoAsync()
    {
        if (!MediaPicker.Default.IsCaptureSupported)
            return null;

        var photo = await MediaPicker.Default.CapturePhotoAsync();
        if (photo is null)
            return null; // user cancelled

        await using var sourceStream = await photo.OpenReadAsync();
        using var original = PlatformImage.FromStream(sourceStream);
        using var resized = original.Resize(MaxDimension, MaxDimension, ResizeMode.Fit);

        using var outputStream = new MemoryStream();
        resized.Save(outputStream, ImageFormat.Jpeg, quality: 0.9f);

        return new CapturedPhotoFile(
            outputStream.ToArray(),
            ImageContentType,
            $"camera-{DateTime.Now:yyyyMMddHHmmss}.jpg");
    }
}
