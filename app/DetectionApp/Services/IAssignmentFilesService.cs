using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DetectionApp.Services
{
	internal interface IAssignmentFilesService
	{
		public void UploadFile(string filePath, string fileName);
		public void DownloadFile(string blobName, string downloadFilePath);
		public bool DeleteFile(string blobName);
		public Stream TemporaryDownloadFile(string blobName);
	}
}
