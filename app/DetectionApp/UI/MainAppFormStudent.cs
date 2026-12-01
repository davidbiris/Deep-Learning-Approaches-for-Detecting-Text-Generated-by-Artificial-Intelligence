using DetectionApp.Domain;
using DetectionApp.Persistence;
using DetectionApp.Services;
using DetectionApp.Utils;
using System.ComponentModel;
using System.Data.SqlClient;

namespace DetectionApp
{
	public partial class MainAppFormStudent : Form
	{
		private Account account { get; set; }

		IAssignmentFilesService assignmentRequirementsDownloader;

		IAssignmentService assignmentService;

		public MainAppFormStudent(Account account)
		{
			InitializeComponent();
			CustomizeStudentUI();
			assignmentRequirementsDownloader = new AssignmentFilesService("requirements");

			assignmentService = new AssignmentService();

			this.account = account;
			PopulateAssignments();
			this.WindowState = FormWindowState.Maximized;
		}

		private void PopulateAssignments()
		{
			listViewAssignments.Items.Clear();

			var assignments = assignmentService.RetrieveAssignmentsForStudent(account.email);
			foreach (var assignment in assignments)
			{
				var listViewItem = new ListViewItem(assignment.AssignmentName);
				listViewItem.SubItems.Add(assignment.Grade == -1 ? "Not Graded" : assignment.Grade.ToString());
				listViewItem.SubItems.Add(assignment.AiDetectionScore == -1 ? "Not Tested" : assignment.AiDetectionScore.ToString());
				listViewItem.SubItems.Add(assignment.SubmissionExtension.Trim() == "" ? "Not Submitted" : "Submitted");
				listViewItem.Tag = assignment;
				listViewAssignments.Items.Add(listViewItem);
			}
		}

		private void listViewAssignments_MouseClick(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				var hitTestInfo = listViewAssignments.HitTest(e.Location);
				if (hitTestInfo.Item != null)
				{
					listViewAssignments.ContextMenuStrip = contextMenuStripForAssignments;
					contextMenuStripForAssignments.Show(listViewAssignments, e.Location);
				}
			}
		}

		private void DownloadRequirement_Click(object sender, EventArgs e)
		{
			if (listViewAssignments.SelectedItems.Count > 0)
			{
				var selectedAssignment = (Assignment)listViewAssignments.SelectedItems[0].Tag;
				string blobName = selectedAssignment.AssignmentId.ToString() + selectedAssignment.AssignmentExtension.ToString();

				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.FileName = blobName;
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					assignmentRequirementsDownloader.DownloadFile(blobName, saveFileDialog.FileName);
					MessageBox.Show("Download completed successfully.");
				}
			}
		}

		private void UploadSolution_Click(object sender, EventArgs e)
		{
			if (listViewAssignments.SelectedItems.Count > 0)
			{
				var selectedAssignment = (Assignment)listViewAssignments.SelectedItems[0].Tag;
				string asignmentId = selectedAssignment.AssignmentId.ToString();

				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = "PDF Files (*.pdf)|*.pdf|Text Files (*.txt)|*.txt|Word Documents (*.docx)|*.docx";

				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					string selectedFilePath = openFileDialog.FileName;
					int response = assignmentService.UploadAssignmentSubmission(asignmentId, selectedFilePath, account.account_id);

					switch (response)
					{
						case -2:
							MessageBox.Show("File not chosen.");
							break;
						case -1:
							MessageBox.Show("A submission for this assignment already exists.");
							break;
						case 0:
							PopulateAssignments();
							MessageBox.Show("Solution uploaded successfully");
							break;
						case 1:
							MessageBox.Show("File upload failed");
							break;
						case 2:
							MessageBox.Show("An error occurred");
							break;
					}
				}
			}
		}

		private void deleteItem_Click(object sender, EventArgs e)
		{
			if (listViewAssignments.SelectedItems.Count > 0)
			{
				var selectedAssignment = (Assignment)listViewAssignments.SelectedItems[0].Tag;
				string asignmentId = selectedAssignment.AssignmentId.ToString();

				int response = assignmentService.DeleteAssignmentSubmission(asignmentId, account.account_id);
				switch (response)
				{
					case -1:
						MessageBox.Show("No eligible submission found for deletion.");
						break;
					case 0:
						PopulateAssignments();
						MessageBox.Show("Submission and file deleted successfully.");
						break;
					case 1:
						MessageBox.Show("Failed to delete the file from Azure Blob Storage.");
						break;
					case 2:
						MessageBox.Show("An error occurred while deleting the submission");
						break;
				}
			}
		}

		private void MainAppFormStudent_Load(object sender, EventArgs e)
		{

		}

		private void contextMenuStripForAssignments_Opening(object sender, CancelEventArgs e)
		{

		}

		private void aiDetector_button_Click(object sender, EventArgs e)
		{
			DetectorForm detectorForm = new DetectorForm();
			detectorForm.Show();
		}
	}
}
