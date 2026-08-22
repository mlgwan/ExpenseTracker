using ExpenseTracker.Frontend.UI.Components;

namespace ExpenseTracker.Frontend.Mobile.Services;

internal sealed class CapturedPhotoFile : IPreResizedBrowserFile
{
    private readonly byte[] _data;

    public CapturedPhotoFile(byte[] data, string contentType, string name)
    {
        _data = data;
        ContentType = contentType;
        Name = name;
        LastModified = DateTimeOffset.Now;
        Size = data.Length;
    }

    public string Name { get; }
    public DateTimeOffset LastModified { get; }
    public long Size { get; }
    public string ContentType { get; }

    public Stream OpenReadStream(long maxAllowedSize = 512000, CancellationToken cancellationToken = default)
    {
        if (Size > maxAllowedSize)
            throw new IOException($"The file being read exceeds the maximum allowed size of {maxAllowedSize} bytes.");
        return new MemoryStream(_data, writable: false);
    }
}
