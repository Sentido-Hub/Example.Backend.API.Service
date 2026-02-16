namespace Example.Project.Core.Entities
{
    public class ImageProperties
    {
        public long ContentLength { get; init; }
        public string ContentType { get; init; }
        public DateTimeOffset LastModified { get; init; }

        public ImageProperties(long contentLength, string contentType, DateTimeOffset lastModified)
        {
            ContentLength = contentLength;
            ContentType = contentType;
            LastModified = lastModified;
        }
    }
}