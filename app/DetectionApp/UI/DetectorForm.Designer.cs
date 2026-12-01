namespace DetectionApp
{
	partial class DetectorForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			detectTextButton = new Button();
			detectFileButton = new Button();
			detectPanel = new Panel();
			filePathLabel = new Label();
			attachFileButton = new Button();
			analyzeButton = new Button();
			inputTextBox = new RichTextBox();
			infolabel_detect = new Label();
			detectPanel.SuspendLayout();
			SuspendLayout();
			// 
			// detectTextButton
			// 
			detectTextButton.Anchor = AnchorStyles.Top;
			detectTextButton.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
			detectTextButton.Location = new Point(660, 60);
			detectTextButton.Name = "detectTextButton";
			detectTextButton.Size = new Size(121, 45);
			detectTextButton.TabIndex = 0;
			detectTextButton.Text = "Text";
			detectTextButton.UseVisualStyleBackColor = true;
			detectTextButton.Click += detectTextButton_Click;
			// 
			// detectFileButton
			// 
			detectFileButton.Anchor = AnchorStyles.Top;
			detectFileButton.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
			detectFileButton.Location = new Point(507, 60);
			detectFileButton.Name = "detectFileButton";
			detectFileButton.Size = new Size(121, 45);
			detectFileButton.TabIndex = 1;
			detectFileButton.Text = "File";
			detectFileButton.UseVisualStyleBackColor = true;
			detectFileButton.Click += detectFileButton_Click;
			// 
			// detectPanel
			// 
			detectPanel.Anchor = AnchorStyles.Top;
			detectPanel.BackColor = SystemColors.ActiveCaption;
			detectPanel.Controls.Add(filePathLabel);
			detectPanel.Controls.Add(attachFileButton);
			detectPanel.Controls.Add(analyzeButton);
			detectPanel.Controls.Add(inputTextBox);
			detectPanel.Location = new Point(249, 159);
			detectPanel.Name = "detectPanel";
			detectPanel.Size = new Size(834, 657);
			detectPanel.TabIndex = 2;
			// 
			// filePathLabel
			// 
			filePathLabel.AutoSize = true;
			filePathLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
			filePathLabel.Location = new Point(18, 50);
			filePathLabel.Name = "filePathLabel";
			filePathLabel.Size = new Size(0, 21);
			filePathLabel.TabIndex = 9;
			// 
			// attachFileButton
			// 
			attachFileButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
			attachFileButton.Location = new Point(18, 13);
			attachFileButton.Name = "attachFileButton";
			attachFileButton.Size = new Size(386, 34);
			attachFileButton.TabIndex = 8;
			attachFileButton.Text = "📎Attach File";
			attachFileButton.UseVisualStyleBackColor = true;
			attachFileButton.Click += attachFileButton_Click;
			// 
			// analyzeButton
			// 
			analyzeButton.Location = new Point(18, 324);
			analyzeButton.Name = "analyzeButton";
			analyzeButton.Size = new Size(127, 37);
			analyzeButton.TabIndex = 1;
			analyzeButton.Text = "Analyze Text";
			analyzeButton.UseVisualStyleBackColor = true;
			analyzeButton.Click += analyzeButton_Click;
			// 
			// inputTextBox
			// 
			inputTextBox.Location = new Point(18, 13);
			inputTextBox.Name = "inputTextBox";
			inputTextBox.Size = new Size(802, 291);
			inputTextBox.TabIndex = 0;
			inputTextBox.Text = "";
			// 
			// infolabel_detect
			// 
			infolabel_detect.Anchor = AnchorStyles.Top;
			infolabel_detect.AutoSize = true;
			infolabel_detect.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
			infolabel_detect.ForeColor = SystemColors.ControlLightLight;
			infolabel_detect.Location = new Point(353, 9);
			infolabel_detect.Name = "infolabel_detect";
			infolabel_detect.Size = new Size(652, 30);
			infolabel_detect.TabIndex = 3;
			infolabel_detect.Text = "Choose what kind of content you would like to perform detection on:";

			// 
			// DetectorForm
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(51, 51, 51);
			ClientSize = new Size(1264, 681);
			Controls.Add(infolabel_detect);
			Controls.Add(detectPanel);
			Controls.Add(detectFileButton);
			Controls.Add(detectTextButton);
			Name = "DetectorForm";
			Text = "DetectorForm";
			detectPanel.ResumeLayout(false);
			detectPanel.PerformLayout();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private void CustomizeDetectorUI()
		{
			// Panel
			detectPanel.BackColor = Color.FromArgb(28, 28, 28); // Darker grey

			// Buttons
			CustomizeButton(detectTextButton);
			CustomizeButton(detectFileButton);
			CustomizeButton(attachFileButton);
			CustomizeButton(analyzeButton);

			// RichTextBox
			inputTextBox.BackColor = Color.FromArgb(66, 66, 66); // Lighter grey
			inputTextBox.ForeColor = Color.FromArgb(245, 245, 245); // Light grey
			inputTextBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);

			// Labels
			filePathLabel.ForeColor = Color.FromArgb(245, 245, 245); // Light grey
			filePathLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
		}

		private void CustomizeButton(Button btn)
		{
			btn.BackColor = Color.FromArgb(77, 182, 172); // Teal accent
			btn.ForeColor = Color.FromArgb(245, 245, 245); // Light grey
			btn.FlatStyle = FlatStyle.Flat;
			btn.FlatAppearance.BorderSize = 0;
			btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 137, 123); // Darker teal
			btn.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
		}


		private Button detectTextButton;
		private Button detectFileButton;
		private Panel detectPanel;
		private Button analyzeButton;
		private RichTextBox inputTextBox;
		private Button attachFileButton;
		private Label filePathLabel;
		private Label infolabel_detect;
	}
}