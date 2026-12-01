using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DetectionApp.Domain;

namespace DetectionApp.Repositories
{
    public interface IAssignmentRepository
	{
		public DataTable GetAssignmentsByCreator(int createdByAccountId);
		public DataTable GetSubmissionsByAssignmentId(int assignmentId);
		public void UpdateGradeForAssignmentSubmission(int submissionId, float newGrade);
		public int CreateAssignment(List<int> studentAccountIds, string selectedFilePath, string assignmentTitle, string creatorAccountId);
		public List<Tuple<int, string>> GetStudentsByAcademicStaffEmailDomain(string academicStaffEmail);
		public (string Email, string FirstName, string LastName)? GetStudentDetails(int studentId);
		public List<Assignment> RetrieveAssignmentsForStudent(string email);
		public int UploadAssignmentSubmission(string assignmentId, string solutionPath, string accountId);
		public int DeleteAssignmentSubmission(string assignmentId, string studentAccountId);
		public void UpdateAiDetectionScoreForAssignmentSubmission(int submissionId, float newAiScore);
	}
}
