namespace CloudFileManagerAPI.RequestModels
{
    public class Helper
    {
        public enum FileType
        {
            Image = 1,
            Document = 2,
            Video = 3,
            Audio = 4,
            Other = 5
        }

        public FileType GetFileType(string contentType)
        {
            if (contentType.StartsWith("image/"))
                return FileType.Image;

            if (contentType.StartsWith("video/"))
                return FileType.Video;

            if (contentType.StartsWith("audio/"))
                return FileType.Audio;

            if (contentType == "application/pdf" ||
                contentType.Contains("word") ||
                contentType.Contains("text"))
                return FileType.Document;

            return FileType.Other;
        }

        public string GetContentType(string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLower();

            return ext switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".pdf" => "application/pdf",
                ".mp4" => "video/mp4",
                _ => "application/octet-stream"
            };
        }
    }
}
