using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;

namespace CloudFileManagerAPI.Services
{
    public class BlobService
    {
        private readonly string _connectionString;
        private readonly string _containerName;

        public BlobService(IConfiguration config)
        {
            _connectionString = config["AzureBlob:ConnectionString"];
            _containerName = config["AzureBlob:ContainerName"];
        }

        public async Task<string> UploadFileAsync(IFormFile file, string fileName)
        {
            var client = new BlobContainerClient(_connectionString, _containerName);
            await client.CreateIfNotExistsAsync();

            var blob = client.GetBlobClient(fileName);

            using var stream = file.OpenReadStream();

            await blob.UploadAsync(stream, new BlobHttpHeaders
            {
                ContentType = file.ContentType  
            });
            
            return blob.Uri.ToString();
        }

        public async Task<List<string>> GetFilesAsync()
        {
            var client = new BlobContainerClient(_connectionString, _containerName);
            var files = new List<string>();

            await foreach (var blob in client.GetBlobsAsync())
            {
                files.Add(blob.Name);
            }

            return files;
        }

        public async Task DeleteFileAsync(string fileName)
        {
            var client = new BlobContainerClient(_connectionString, _containerName);
            var blob = client.GetBlobClient(fileName);
            await blob.DeleteIfExistsAsync();
        }

        public async Task<string> GenerateShareLinkAsync(string fileName, int expirationMinutes)
        {
            var client = new BlobContainerClient(_connectionString, _containerName);
            var blob = client.GetBlobClient(fileName);

            if (!await blob.ExistsAsync())
                throw new Exception("File not found in storage.");

            var sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = blob.BlobContainerName,
                BlobName = blob.Name,
                Resource = "b",
                StartsOn = DateTimeOffset.UtcNow.AddMinutes(-1), // Prevent clock skew issues
                ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(expirationMinutes)
            };
            sasBuilder.SetPermissions(BlobSasPermissions.Read);

            Uri sasUri = blob.GenerateSasUri(sasBuilder);
            return sasUri.ToString();
        }
    }
}
