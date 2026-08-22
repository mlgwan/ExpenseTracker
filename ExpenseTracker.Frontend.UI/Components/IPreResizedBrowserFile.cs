using Microsoft.AspNetCore.Components.Forms;

namespace ExpenseTracker.Frontend.UI.Components;

// Marker for IBrowserFile implementations whose bytes are already sized/compressed and safe to
// use as-is. RequestImageFileAsync relies on browser JS interop tied to a real
// <input type="file"> element, which synthetic IBrowserFile sources don't have -- ScanImageModal
// checks this marker to skip that call for them. CameraBrowserFile (the web JS camera path) is
// checked separately by concrete type since it predates this interface; any other pre-resized
// source (e.g. a host's native camera capture) implements this instead.
public interface IPreResizedBrowserFile : IBrowserFile
{
}
