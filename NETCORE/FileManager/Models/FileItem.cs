namespace FileManager.Models
{
    public class FileItem
    {
        public string Name { get; set; } = string.Empty;
        public long Size { get; set; }
        public string ContentType { get; set; } = string.Empty;
        public DateTime UploadedOn { get; set; }
    }
}
