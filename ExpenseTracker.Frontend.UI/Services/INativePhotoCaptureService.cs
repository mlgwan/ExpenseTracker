using Microsoft.AspNetCore.Components.Forms;

namespace ExpenseTracker.Frontend.UI.Services;

// Optional host-provided native camera capture. Only ExpenseTracker.Frontend.Mobile registers
// an implementation (backed by MAUI's MediaPicker). When it isn't registered -- the web host
// never registers it -- ScanImageModal falls back to its JS getUserMedia-based CameraCapture
// component instead.
public interface INativePhotoCaptureService
{
    Task<IBrowserFile?> CapturePhotoAsync();
}
