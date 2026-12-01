using DetectionApp.Domain;
using DetectionApp.Services;
using DetectionApp.Utils;
using System.Data;
using System.Data.SqlClient;

namespace DetectionApp.Repositories
{
	public class AssignmentRepository : IAssignmentRepository
	{
		AppConfig config;

		private IAssignmentFilesService assignmentRequirementsUploader;
		private IAssignmentFilesService assignmentSolutionsUploader;
		public AssignmentRepository()
		{
			config = new AppConfig();
			assignmentRequirementsUploader = new AssignmentFilesService("requirements");
			assignmentSolutionsUploader = new AssignmentFilesService("solutions");
		}


		public DataTable GetAssignmentsByCreator(int createdByAccountId)
		{
			using (SqlConnection connection = new SqlConnection(config.ConnectionString))
			{
				string query = "SELECT assignment_id, assignment_name FROM assignments WHERE created_by_account_id = @createdByAccountId";
				SqlCommand command = new SqlCommand(query, connection);
				command.Parameters.AddWithValue("@createdByAccountId", createdByAccountId);

				SqlDataAdapter adapter = new SqlDataAdapter(command);
				DataTable dataTable = new DataTable();
				adapter.Fill(dataTable);

				return dataTable;
			}
		}

		public DataTable GetSubmissionsByAssignmentId(int assignmentId)
		{
			using (SqlConnection connection = new SqlConnection(config.ConnectionString))
			{
				string query = @"SELECT submission_id, student_account_id, ai_detection_score, grade, assignment_extension 
                             FROM assignment_submissions 
                             WHERE assignment_id = @assignmentId";

				SqlCommand command = new SqlCommand(query, connection);
				command.Parameters.AddWithValue("@assignmentId", assignmentId);

				SqlDataAdapter adapter = new SqlDataAdapter(command);
				DataTable dataTable = new DataTable();
				adapter.Fill(dataTable);

				return dataTable;
			}
		}

		public void UpdateGradeForAssignmentSubmission(int submissionId, float newGrade)
		{
			using (SqlConnection connection = new SqlConnection(config.ConnectionString))
			{
				string query = "UPDATE assignment_submissions SET grade = @newGrade WHERE submission_id = @submissionId";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@newGrade", newGrade);
					command.Parameters.AddWithValue("@submissionId", submissionId);

					connection.Open();
					command.ExecuteNonQuery();
				}
			}
		}
		
		public void UpdateAiDetectionScoreForAssignmentSubmission(int submissionId, float newAiScore)
		{
			using (SqlConnection connection = new SqlConnection(config.ConnectionString))
			{
				string query = "UPDATE assignment_submissions SET ai_detection_score = @newAiScore WHERE submission_id = @submissionId";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@newAiScore", newAiScore);
					command.Parameters.AddWithValue("@submissionId", submissionId);

					connection.Open();
					command.ExecuteNonQuery();
				}
			}
		}
		

		public int CreateAssignment(List<int> studentAccountIds, string selectedFilePath, string assignmentTitle, string creatorAccountId)
		{
			using (SqlConnection connection = new SqlConnection(config.ConnectionString))
			{
				connection.Open();
				SqlTransaction transaction = connection.BeginTransaction();

				try
				{
					string assignmentInsertQuery = "INSERT INTO assignments (created_by_account_id, assignment_name, assignment_extension) VALUES (@CreatedByAccountId, @AssignmentName, @assignmentExtension); SELECT SCOPE_IDENTITY();";
					SqlCommand command = new SqlCommand(assignmentInsertQuery, connection, transaction);
					command.Parameters.AddWithValue("@CreatedByAccountId", creatorAccountId);
					command.Parameters.AddWithValue("@AssignmentName", assignmentTitle);
					command.Parameters.AddWithValue("@assignmentExtension", Path.GetExtension(selectedFilePath));

					var assignmentId = (decimal)command.ExecuteScalar();

					foreach (var studentAccountId in studentAccountIds)
					{
						string assigneeInsertQuery = "INSERT INTO assignment_assignees (assignment_id, student_account_id) VALUES (@AssignmentId, @StudentAccountId);";
						command = new SqlCommand(assigneeInsertQuery, connection, transaction);
						command.Parameters.AddWithValue("@AssignmentId", assignmentId);
						command.Parameters.AddWithValue("@StudentAccountId", studentAccountId);
						command.ExecuteNonQuery();
					}

					transaction.Commit();

					var fileName = assignmentId.ToString();
					string ext = Path.GetExtension(selectedFilePath);
					assignmentRequirementsUploader.UploadFile(selectedFilePath, fileName + ext);
					return 0;
				}
				catch (Exception)
				{
					transaction.Rollback();
					return 1;
				}
			}
		}

		public List<Tuple<int, string>> GetStudentsByAcademicStaffEmailDomain(string academicStaffEmail)
		{
			string emailDomain = academicStaffEmail.Split('@')[1];
			List<Tuple<int, string>> students = new List<Tuple<int, string>>();

			using (SqlConnection connection = new SqlConnection(config.ConnectionString))
			{
				connection.Open();
				string selectStudentsQuery = @"
				SELECT account_id, email 
				FROM accounts 
				WHERE account_type = 'student' AND email LIKE @EmailDomain";
				SqlCommand command = new SqlCommand(selectStudentsQuery, connection);
				command.Parameters.AddWithValue("@EmailDomain", "%" + emailDomain);

				using (SqlDataReader reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						int studentId = reader.GetInt32(0);
						string studentEmail = reader.GetString(1);
						students.Add(new Tuple<int, string>(studentId, studentEmail));
					}
				}
			}
			return students;
		}

		public (string Email, string FirstName, string LastName)? GetStudentDetails(int studentId)
		{
			using (SqlConnection connection = new SqlConnection(config.ConnectionString))
			{
				connection.Open();
				string query = "SELECT email, first_name, last_name FROM accounts WHERE account_id = @StudentId AND account_type = 'student'";
				SqlCommand command = new SqlCommand(query, connection);
				command.Parameters.AddWithValue("@StudentId", studentId);

				using (SqlDataReader reader = command.ExecuteReader())
				{
					if (reader.Read())
					{
						var email = reader["email"].ToString();
						var firstName = reader["first_name"].ToString();
						var lastName = reader["last_name"].ToString();
						if (email != null && firstName != null && lastName != null)
							return (email, firstName, lastName);
					}
				}
			}
			return null;
		}


		public List<Assignment> RetrieveAssignmentsForStudent(string email)
		{
			List<Assignment> assignments = new List<Assignment>();

			using (SqlConnection connection = new SqlConnection(config.ConnectionString))
			{
				connection.Open();
				string query = @"
					SELECT 
					a.assignment_id, 
					a.created_by_account_id, 
					a.assignment_name, 
					a.assignment_extension,
					asub.grade, 
					asub.ai_detection_score,
					asub.assignment_extension
					FROM assignments a
					INNER JOIN assignment_assignees aa ON a.assignment_id = aa.assignment_id
					INNER JOIN accounts acc ON aa.student_account_id = acc.account_id
					LEFT JOIN assignment_submissions asub ON a.assignment_id = asub.assignment_id AND aa.student_account_id = asub.student_account_id
					WHERE acc.email = @Email";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@Email", email);

					using (SqlDataReader reader = command.ExecuteReader())
					{
						while (reader.Read())
						{
							int assignmentId = reader.GetInt32(0);
							int created_by_account_id = reader.GetInt32(1);
							string assignmentName = reader.GetString(2);
							string assignmentExtension = reader.GetString(3);
							float grade = reader.IsDBNull(4) ? -1 : (float)reader.GetDouble(4);
							float aiDetectionScore = reader.IsDBNull(5) ? -1 : (float)reader.GetDouble(5);
							string submissionExtension = reader.IsDBNull(6) ? "" : reader.GetString(6);

							Assignment assignment = new Assignment(
								assignmentId,
								created_by_account_id,
								assignmentName,
								assignmentExtension,
								grade,
								aiDetectionScore,
								submissionExtension);
							assignments.Add(assignment);
						}
					}
				}
			}

			return assignments;
		}

		public int UploadAssignmentSubmission(string assignmentId, string solutionPath, string accountId)
		{
			if (solutionPath.Trim() == string.Empty)
			{
				return -2;
			}

			using (SqlConnection connection = new SqlConnection(config.ConnectionString))
			{
				connection.Open();
				SqlTransaction transaction = connection.BeginTransaction();

				string checkQuery = "SELECT COUNT(1) FROM assignment_submissions WHERE assignment_id = @AssignmentId AND student_account_id = @StudentAccountId";
				SqlCommand checkCommand = new SqlCommand(checkQuery, connection, transaction);
				checkCommand.Parameters.AddWithValue("@AssignmentId", assignmentId);
				checkCommand.Parameters.AddWithValue("@StudentAccountId", accountId);

				int exists = (int)checkCommand.ExecuteScalar();
				if (exists > 0)
				{
					transaction.Rollback();
					return -1;
					
				}

				try
				{
					string assignmentInsertQuery = "INSERT INTO assignment_submissions (assignment_id, student_account_id, assignment_extension) VALUES (@AssignmentId, @StudentAccountId, @AssignmentExtension); SELECT SCOPE_IDENTITY();";
					SqlCommand command = new SqlCommand(assignmentInsertQuery, connection, transaction);
					command.Parameters.AddWithValue("@AssignmentId", assignmentId);
					command.Parameters.AddWithValue("@StudentAccountId", accountId);
					command.Parameters.AddWithValue("@AssignmentExtension", Path.GetExtension(solutionPath));

					var submissionId = (decimal)command.ExecuteScalar();

					try
					{
						var fileName = assignmentId.ToString();
						string ext = Path.GetExtension(solutionPath);
						assignmentSolutionsUploader.UploadFile(solutionPath, submissionId + ext);

						transaction.Commit();

						return 0;
					}
					catch (Exception)
					{
						transaction.Rollback();
						return 1;
						
					}
				}
				catch (Exception)
				{
					transaction.Rollback();
					return 2;
				}
			}
		}


		public int DeleteAssignmentSubmission(string assignmentId, string studentAccountId)
		{
			using (SqlConnection connection = new SqlConnection(config.ConnectionString))
			{
				connection.Open();
				SqlTransaction transaction = connection.BeginTransaction();

				try
				{
					string checkQuery = "SELECT COUNT(1) FROM assignment_submissions WHERE assignment_id = @AssignmentId AND student_account_id = @StudentAccountId AND grade IS NULL AND ai_detection_score IS NULL and assignment_extension IS NOT NULL";
					SqlCommand checkCommand = new SqlCommand(checkQuery, connection, transaction);
					checkCommand.Parameters.AddWithValue("@AssignmentId", assignmentId);
					checkCommand.Parameters.AddWithValue("@StudentAccountId", studentAccountId);

					int exists = (int)checkCommand.ExecuteScalar();
					if (exists == 0)
					{
						transaction.Rollback();
						return -1;
					}

					string getIdQuery = "SELECT submission_id FROM assignment_submissions WHERE assignment_id = @AssignmentId AND student_account_id = @StudentAccountId AND grade IS NULL AND ai_detection_score IS NULL and assignment_extension IS NOT NULL";
					SqlCommand getIdCommand = new SqlCommand(getIdQuery, connection, transaction);
					getIdCommand.Parameters.AddWithValue("@AssignmentId", assignmentId);
					getIdCommand.Parameters.AddWithValue("@StudentAccountId", studentAccountId);

					int submissionId = (int)getIdCommand.ExecuteScalar();

					string getExtensionQuery = "SELECT assignment_extension FROM assignment_submissions WHERE assignment_id = @AssignmentId AND student_account_id = @StudentAccountId AND grade IS NULL AND ai_detection_score IS NULL and assignment_extension IS NOT NULL";
					SqlCommand getExtensionCommand = new SqlCommand(getExtensionQuery, connection, transaction);
					getExtensionCommand.Parameters.AddWithValue("@AssignmentId", assignmentId);
					getExtensionCommand.Parameters.AddWithValue("@StudentAccountId", studentAccountId);

					string assignmentExtension = (string)getExtensionCommand.ExecuteScalar();

					string deleteQuery = "DELETE FROM assignment_submissions WHERE assignment_id = @AssignmentId AND student_account_id = @StudentAccountId";
					SqlCommand deleteCommand = new SqlCommand(deleteQuery, connection, transaction);
					deleteCommand.Parameters.AddWithValue("@AssignmentId", assignmentId);
					deleteCommand.Parameters.AddWithValue("@StudentAccountId", studentAccountId);

					deleteCommand.ExecuteNonQuery();

					if (assignmentSolutionsUploader.DeleteFile(submissionId + assignmentExtension))
					{
						transaction.Commit();
						return 0;
					}
					else
					{
						transaction.Rollback();
						return 1;
					}
				}
				catch (Exception)
				{
					transaction.Rollback();
					return 2;
				}
			}
		}
	}
}
