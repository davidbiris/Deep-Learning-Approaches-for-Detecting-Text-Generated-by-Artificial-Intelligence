using Azure.Storage.Blobs;
using DetectionApp.Utils;

namespace DetectionApp.Persistence
{
    public class AssignmentFilesRepository : IAssignmentFilesRepository
    {
		AppConfig config;
		private BlobServiceClient _blobServiceClient;
        private BlobContainerClient _containerClient;

        public AssignmentFilesRepository(string containerName)
        {
			config = new AppConfig();
			_blobServiceClient = new BlobServiceClient(config.StorageConnectionString);
            _containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        }

        public void UploadFile(string filePath, string fileName)
        {
            var blobClient = _containerClient.GetBlobClient(fileName);
            using var uploadFileStream = File.OpenRead(filePath);
            blobClient.Upload(uploadFileStream, true);
            uploadFileStream.Close();
        }

        public void DownloadFile(string blobName, string downloadFilePath)
        {
            var blobClient = _containerClient.GetBlobClient(blobName);
            var downloadResponse = blobClient.DownloadContent();
            var download = downloadResponse.Value;

            using (var downloadStream = download.Content.ToStream())
            {
                using (var fileStream = File.OpenWrite(downloadFilePath))
                {
                    downloadStream.CopyTo(fileStream);
                }
            }
        }

		public Stream TemporaryDownloadFile(string blobName)
		{
			var blobClient = _containerClient.GetBlobClient(blobName);
			var downloadResponse = blobClient.DownloadContent();
			return downloadResponse.Value.Content.ToStream();
		}

		public bool DeleteFile(string blobName)
        {
            var blobClient = _containerClient.GetBlobClient(blobName);
            var result = blobClient.DeleteIfExists();
            return result.Value;
        }
    }
}
