using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using DocumentFormat.OpenXml.Packaging;
using DetectionApp.Domain;

namespace DetectionApp
{
    public partial class DetectorForm : Form
	{
		public DetectorForm()
		{
			InitializeComponent();
			CustomizeDetectorUI();
			attachFileButton.Hide();
			filePathLabel.Hide();
			inputTextBox.Hide();
			detectPanel.Hide();
			this.WindowState = FormWindowState.Maximized;
		}

		private void detectTextButton_Click(object sender, EventArgs e)
		{
			detectPanel.Show();
			inputTextBox.Show();

			attachFileButton.Hide();
			filePathLabel.Hide();
		}

		private void detectFileButton_Click(object sender, EventArgs e)
		{
			detectPanel.Show();
			attachFileButton.Show();
			filePathLabel.Show();

			inputTextBox.Hide();
		}
		private void attachFileButton_Click(object sender, EventArgs e)
		{
			using (OpenFileDialog openFileDialog = new OpenFileDialog())
			{
				openFileDialog.InitialDirectory = "c:\\";
				openFileDialog.Filter = "PDF Files (*.pdf)|*.pdf|Text Files (*.txt)|*.txt|Word Documents (*.docx)|*.docx"; 
				openFileDialog.RestoreDirectory = true;

				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					filePathLabel.Text = openFileDialog.FileName;
				}
			}
		}

		private void analyzeButton_Click(object sender, EventArgs e)
		{
			if(attachFileButton.Visible)
			{
				AnalyzeFile();
			}
			else
			{
				AnalyzeText();
			}
		}

		private void AnalizeTextAsString(string text)
		{
			float result = Model.EvaluateText(text);
			if (result < 0)
			{
				MessageBox.Show("Something went wrong. Please try again.");
				return;
			}
			MessageBox.Show($"It's {result * 100}% likely that the text is AI-generated.");
		}

		private void AnalyzeText()
		{
			if (inputTextBox.Text.Trim() == string.Empty)
			{
				MessageBox.Show("Please input some text.");
				return;
			}
			AnalizeTextAsString(inputTextBox.Text);
		}

		private void AnalyzeFile()
		{
			if(filePathLabel.Text.Trim() == string.Empty) {
				MessageBox.Show("Please attach a file.");
				return;
			}
			string filePath = filePathLabel.Text.Trim();

			string text = "";
			if (Utils.Utils.IsPdf(filePath)) {
				text = Utils.Utils.ExtractTextFromPdf(filePath);
			}
			else if(Utils.Utils.IsWord(filePath)) {
				text = Utils.Utils.ExtractTextFromWord(filePath);
			}
			else if(Utils.Utils.IsTxt(filePath)) {
				text = Utils.Utils.ExtractTextFromTxt(filePath);
			}

			if(text.Trim() == string.Empty) {
				MessageBox.Show("Invalid file type.");
				return;
			}
			AnalizeTextAsString(text);
		}

		
	}
}
