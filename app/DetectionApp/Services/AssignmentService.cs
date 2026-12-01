using DetectionApp.Domain;
using DetectionApp.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DetectionApp.Services
{
    public class AssignmentService : IAssignmentService
	{
		IAssignmentRepository assignmentRepository;
		public AssignmentService() { 
		
			assignmentRepository = new AssignmentRepository();
		}
		public int CreateAssignment(List<int> studentAccountIds, string selectedFilePath, string assignmentTitle, string creatorAccountId)
		{
			return assignmentRepository.CreateAssignment(studentAccountIds, selectedFilePath, assignmentTitle, creatorAccountId);
		}

		public DataTable GetAssignmentsByCreator(int createdByAccountId)
		{
			return assignmentRepository.GetAssignmentsByCreator(createdByAccountId);
		}

		public (string Email, string FirstName, string LastName)? GetStudentDetails(int studentId)
		{
			return assignmentRepository.GetStudentDetails(studentId);
		}

		public List<Tuple<int, string>> GetStudentsByAcademicStaffEmailDomain(string academicStaffEmail)
		{
			return assignmentRepository.GetStudentsByAcademicStaffEmailDomain(academicStaffEmail);
		}

		public DataTable GetSubmissionsByAssignmentId(int assignmentId)
		{
			return assignmentRepository.GetSubmissionsByAssignmentId(assignmentId);	
		}

		public void UpdateGradeForAssignmentSubmission(int submissionId, float newGrade)
		{
			 assignmentRepository.UpdateGradeForAssignmentSubmission(submissionId, newGrade);
		}

		public List<Assignment> RetrieveAssignmentsForStudent(string email)
		{
			return assignmentRepository.RetrieveAssignmentsForStudent(email);
		}

		public int UploadAssignmentSubmission(string assignmentId, string solutionPath, string accountId)
		{
			return assignmentRepository.UploadAssignmentSubmission(assignmentId, solutionPath, accountId);
		}

		public int DeleteAssignmentSubmission(string assignmentId, string studentAccountId)
		{
			return assignmentRepository.DeleteAssignmentSubmission(assignmentId, studentAccountId);
		}

		public void UpdateAiDetectionScoreForAssignmentSubmission(int submissionId, float newAiScore)
		{
			assignmentRepository.UpdateAiDetectionScoreForAssignmentSubmission(submissionId, newAiScore);
		}
	}
}
