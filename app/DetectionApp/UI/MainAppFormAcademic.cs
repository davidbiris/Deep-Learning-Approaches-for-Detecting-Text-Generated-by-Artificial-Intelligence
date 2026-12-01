using DetectionApp.Domain;
using DetectionApp.Persistence;
using DetectionApp.Repositories;
using DetectionApp.Services;
using DetectionApp.Utils;
using DocumentFormat.OpenXml.Office.CustomUI;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace DetectionApp
{
	public partial class MainAppFormAcademic : Form
	{
		private Account account { get; set; }

		private IAssignmentService assignmentService;
		private IAssignmentFilesService assignmentSolutionsDownloader;
		List<int> studentsList = new List<int>();
		public MainAppFormAcademic(Account academicAccount)
		{
			InitializeComponent();
			AdjustColorScheme();
			CustomizeTextUI();
			account = academicAccount;

			assignmentSolutionsDownloader = new AssignmentFilesService("solutions");
			assignmentService = new AssignmentService();

			this.WindowState = FormWindowState.Maximized;

			addassignment_button.Show();
			seeAssignments_button.Show();
			addassignment_panel.Hide();
			seeAssignments_panel.Hide();
			PopulateStudentList(account.email);
		}

		private void addassignment_button_Click(object sender, EventArgs e)
		{
			addassignment_button.Hide();
			seeAssignments_button.Hide();
			seeAssignments_panel.Hide();
			aiDetector_button.Hide();

			addassignment_panel.Show();
		}

		private void seeAssignments_button_Click(object sender, EventArgs e)
		{
			addassignment_button.Hide();
			seeAssignments_button.Hide();
			addassignment_panel.Hide();
			aiDetector_button.Hide();

			seeAssignments_panel.Show();

			DisplayAssignments(Int32.Parse(account.account_id));
		}

		private void DisplayAssignments(int createdByAccountId)
		{
			assignmentsListBox.DataSource = null;
			assignmentsListBox.Items.Clear();

			DataTable assignments = assignmentService.GetAssignmentsByCreator(createdByAccountId);

			assignmentsListBox.DataSource = assignments;
			assignmentsListBox.DisplayMember = "assignment_name";
			assignmentsListBox.ValueMember = "assignment_id";
		}

		private void assignmentsListBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (assignmentsListBox.SelectedIndex != -1)
			{
				DataRowView selectedRow = (DataRowView)assignmentsListBox.SelectedItem;
				int assignmentId = Convert.ToInt32(selectedRow["assignment_id"]);
				DisplaySubmissions(assignmentId);
			}
		}
		private void DisplaySubmissions(int assignmentId)
		{
			DataTable dataTable = assignmentService.GetSubmissionsByAssignmentId(assignmentId);
			submissionsDataGridView.DataSource = dataTable;
		}

		private void downloadSubmission_button_Click(object sender, EventArgs e)
		{
			if (submissionsDataGridView.SelectedRows.Count > 0)
			{
				var selectedRow = submissionsDataGridView.SelectedRows[0];

				if (selectedRow.Cells["assignment_extension"].Value != null)
				{
					int submissionId = Convert.ToInt32(selectedRow.Cells["submission_id"].Value);
					var assignmentExtension = selectedRow.Cells["assignment_extension"].Value.ToString();

					if (!string.IsNullOrWhiteSpace(assignmentExtension))
					{
						string blobName = submissionId.ToString() + assignmentExtension;
						SaveFileDialog saveFileDialog = new SaveFileDialog();
						saveFileDialog.FileName = blobName;
						if (saveFileDialog.ShowDialog() == DialogResult.OK)
						{
							assignmentSolutionsDownloader.DownloadFile(blobName, saveFileDialog.FileName);
							MessageBox.Show("Download completed successfully.");
						}
					}
					else
					{
						MessageBox.Show("The selected submission does not have a valid file extension.");
					}
				}
				else
				{
					MessageBox.Show("The selected submission does not have a file extension.");
				}
			}
			else
			{
				MessageBox.Show("Please select a submission to download.");
			}
		}

		private void submissionsDataGridView_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			if (submissionsDataGridView.Columns[e.ColumnIndex].Name == "grade")
			{
				var newGradeValue = submissionsDataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
				if (newGradeValue != null)
				{
					int submissionId = Convert.ToInt32(submissionsDataGridView.Rows[e.RowIndex].Cells["submission_id"].Value);

					assignmentService.UpdateGradeForAssignmentSubmission(submissionId, Convert.ToSingle(newGradeValue));
				}
			}
		}

		private void addassignmentback_button_Click(object sender, EventArgs e)
		{
			addassignment_button.Show();
			seeAssignments_button.Show();
			seeAssignments_panel.Hide();
			addassignment_panel.Hide();
			aiDetector_button.Show();
		}

		private void seeassignmentsback_button_Click(object sender, EventArgs e)
		{
			addassignment_button.Show();
			seeAssignments_button.Show();
			addassignment_panel.Hide();
			seeAssignments_panel.Hide();
			aiDetector_button.Show();
		}

		private void attachfile_button_Click(object sender, EventArgs e)
		{
			using (OpenFileDialog openFileDialog = new OpenFileDialog())
			{
				openFileDialog.InitialDirectory = "c:\\";
				openFileDialog.Filter = "All files (*.*)|*.*";
				openFileDialog.FilterIndex = 2;
				openFileDialog.RestoreDirectory = true;

				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					pathLabel.Text = openFileDialog.FileName;
				}
			}
		}

		private void sendassignment_button_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(pathLabel.Text))
			{
				try
				{
					sendAssignmentToStudents(studentsList, pathLabel.Text);
				}
				catch (Exception ex)
				{
					MessageBox.Show($"An error occurred: {ex.Message}");
				}
			}
			else
			{
				MessageBox.Show("Please select a file first.");
			}
		}

		private void sendAssignmentToStudents(List<int> studentAccountIds, string selectedFilePath)
		{
			if (!string.IsNullOrEmpty(selectedFilePath) && studentAccountIds.Any())
			{
				int response = assignmentService.CreateAssignment(studentAccountIds, selectedFilePath, assignemnttitle_box.Text, account.account_id);
				if (response == 0)
					MessageBox.Show("Assignment sent and file uploaded successfully");
				else
					MessageBox.Show($"An error occurred");
			}
			else
			{
				MessageBox.Show("Please select a file and at least one student.");
			}
		}

		private void PopulateStudentList(string academicStaffEmail)
		{
			try
			{
				var students = assignmentService.GetStudentsByAcademicStaffEmailDomain(academicStaffEmail);
				foreach (var student in students)
				{
					studentListBox.Items.Add($"Email : {student.Item2}, ID: {student.Item1}");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"An error occurred while fetching students: {ex.Message}");
			}
		}

		private void studentListBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (studentListBox.SelectedItem == null)
				return;

			var selectedItem = studentListBox.SelectedItem.ToString();
			if (selectedItem == null)
			{
				MessageBox.Show("No selected student.");
				return;
			}

			int studentId = Utils.Utils.ExtractStudentIdFromString(selectedItem);

			if (studentId == -1)
			{
				MessageBox.Show("Error parsing student ID");
				return;
			}

			var studentDetails = assignmentService.GetStudentDetails(studentId);

			if (studentDetails == null)
			{
				MessageBox.Show("No students matched.");
				return;
			}

			(string Email, string FirstName, string LastName) = studentDetails.Value;

			if (studentsList.Contains(studentId))
			{
				studentsList.Remove(studentId);
				asigneeslist.Items.Remove($"{Email}, Id: {studentId}");
				MessageBox.Show($"Student {FirstName} {LastName} removed");
			}
			else
			{
				studentsList.Add(studentId);
				asigneeslist.Items.Add($"{Email}, Id: {studentId}");
				MessageBox.Show($"Student {FirstName} {LastName} added");
			}
		}

		private void addassignment_panel_Paint(object sender, PaintEventArgs e)
		{

		}

		private void aiDetector_button_Click(object sender, EventArgs e)
		{
			DetectorForm detectorForm = new DetectorForm();
			detectorForm.Show();
		}

		private void aiCheckSubmission_button_Click(object sender, EventArgs e)
		{
			if (submissionsDataGridView.SelectedRows.Count > 0)
			{
				var selectedRow = submissionsDataGridView.SelectedRows[0];

				if (selectedRow.Cells["assignment_extension"].Value != null)
				{
					int submissionId = Convert.ToInt32(selectedRow.Cells["submission_id"].Value);
					var assignmentExtension = selectedRow.Cells["assignment_extension"].Value.ToString();

					if (!string.IsNullOrWhiteSpace(assignmentExtension))
					{
						string blobName = submissionId.ToString() + assignmentExtension;

						using (var fileStream = assignmentSolutionsDownloader.TemporaryDownloadFile(blobName))
						{
							string text = "";

							if (Utils.Utils.IsPdf(fileStream))
							{
								fileStream.Seek(0, SeekOrigin.Begin);
								text = Utils.Utils.ExtractTextFromPdf(fileStream);
							}
							else if (Utils.Utils.IsWord(fileStream))
							{
								fileStream.Seek(0, SeekOrigin.Begin);
								text = Utils.Utils.ExtractTextFromWord(fileStream);
							}
							else if (Utils.Utils.IsTxt(fileStream))
							{
								fileStream.Seek(0, SeekOrigin.Begin);
								text = Utils.Utils.ExtractTextFromTxt(fileStream);
							}

							if (text.Trim() == string.Empty)
							{
								MessageBox.Show("Invalid file type.");
								return;
							}

							float result = Model.EvaluateText(text);
							int resultint = (int)(Model.EvaluateText(text) * 10000);
							float detectionScore = (float)resultint / 100f;
							if (result < 0)
							{
								MessageBox.Show("Something went wrong. Please try again.");
								return;
							}
							MessageBox.Show($"It's {detectionScore}% likely that the text is AI-generated.");
							selectedRow.Cells["ai_detection_score"].Value = detectionScore;
							assignmentService.UpdateAiDetectionScoreForAssignmentSubmission(submissionId, detectionScore);
						}	
					}
					else
					{
						MessageBox.Show("The selected submission does not have a valid file extension.");
					}
				}
				else
				{
					MessageBox.Show("The selected submission does not have a file extension.");
				}
			}
			else
			{
				MessageBox.Show("Please select a submission to check.");
			}
		}
	}
}
