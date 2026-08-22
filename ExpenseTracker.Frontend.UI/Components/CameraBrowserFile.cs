using Microsoft.AspNetCore.Components.Forms;

namespace ExpenseTracker.Frontend.UI.Components
{
    internal sealed class CameraBrowserFile : IBrowserFile
    {
        private readonly byte[] _data;

        public CameraBrowserFile(byte[] data, string contentType, string name)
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
}
