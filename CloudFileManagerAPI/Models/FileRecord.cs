namespace CloudFileManagerAPI.Models
{
    public class FileRecord
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string BlobUrl { get; set; }
        public DateTime UploadedOn { get; set; }
    }
}
