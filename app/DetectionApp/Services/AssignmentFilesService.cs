using DetectionApp.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DetectionApp.Services
{
	internal class AssignmentFilesService : IAssignmentFilesService
	{
		IAssignmentFilesRepository assignmentFilesRepository;
		public AssignmentFilesService(string containerName) {
			assignmentFilesRepository = new AssignmentFilesRepository(containerName);
		}

		public bool DeleteFile(string blobName)
		{
			return assignmentFilesRepository.DeleteFile(blobName);	
		}

		public void DownloadFile(string blobName, string downloadFilePath)
		{
			assignmentFilesRepository.DownloadFile(blobName, downloadFilePath);	
		}

		public Stream TemporaryDownloadFile(string blobName)
		{
			return assignmentFilesRepository.TemporaryDownloadFile(blobName);
		}

		public void UploadFile(string filePath, string fileName)
		{
			assignmentFilesRepository.UploadFile(filePath, fileName);
		}
	}
}
