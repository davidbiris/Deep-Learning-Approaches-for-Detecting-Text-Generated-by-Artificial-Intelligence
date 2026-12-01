namespace DetectionApp
{
	partial class MainAppFormAcademic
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
			addassignment_panel = new Panel();
			chooseStudents_label = new Label();
			studentListBox = new ListBox();
			pathLabel = new Label();
			sendassignment_button = new Button();
			attachfile_button = new Button();
			assignemnttitle_box = new TextBox();
			addassignmentback_button = new Button();
			asigneeslist = new ListBox();
			addassignment_button = new Button();
			seeAssignments_button = new Button();
			seeAssignments_panel = new Panel();
			aiCheckSubmission_button = new Button();
			downloadSubmission_button = new Button();
			submissionsDataGridView = new DataGridView();
			assignmentsListBox = new ListBox();
			seeassignmentsback_button = new Button();
			aiDetector_button = new Button();
			addassignment_panel.SuspendLayout();
			seeAssignments_panel.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)submissionsDataGridView).BeginInit();
			SuspendLayout();
			// 
			// addassignment_panel
			// 
			addassignment_panel.Anchor = AnchorStyles.Top;
			addassignment_panel.AutoSize = true;
			addassignment_panel.BackColor = Color.DarkSlateGray;
			addassignment_panel.Controls.Add(chooseStudents_label);
			addassignment_panel.Controls.Add(studentListBox);
			addassignment_panel.Controls.Add(pathLabel);
			addassignment_panel.Controls.Add(sendassignment_button);
			addassignment_panel.Controls.Add(attachfile_button);
			addassignment_panel.Controls.Add(assignemnttitle_box);
			addassignment_panel.Controls.Add(addassignmentback_button);
			addassignment_panel.Controls.Add(asigneeslist);
			addassignment_panel.Location = new Point(131, 120);
			addassignment_panel.Name = "addassignment_panel";
			addassignment_panel.Size = new Size(1295, 790);
			addassignment_panel.TabIndex = 1;
			addassignment_panel.Paint += addassignment_panel_Paint;
			// 
			// chooseStudents_label
			// 
			chooseStudents_label.AutoSize = true;
			chooseStudents_label.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
			chooseStudents_label.ForeColor = Color.White;
			chooseStudents_label.Location = new Point(541, 85);
			chooseStudents_label.Name = "chooseStudents_label";
			chooseStudents_label.Size = new Size(200, 21);
			chooseStudents_label.TabIndex = 11;
			chooseStudents_label.Text = "Click Students to Add Them";
			// 
			// studentListBox
			// 
			studentListBox.BackColor = Color.DarkCyan;
			studentListBox.FormattingEnabled = true;
			studentListBox.ItemHeight = 15;
			studentListBox.Location = new Point(541, 112);
			studentListBox.Name = "studentListBox";
			studentListBox.Size = new Size(331, 424);
			studentListBox.TabIndex = 10;
			studentListBox.SelectedIndexChanged += studentListBox_SelectedIndexChanged;
			// 
			// pathLabel
			// 
			pathLabel.AutoSize = true;
			pathLabel.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point);
			pathLabel.ForeColor = Color.White;
			pathLabel.Location = new Point(106, 184);
			pathLabel.Name = "pathLabel";
			pathLabel.Size = new Size(0, 21);
			pathLabel.TabIndex = 9;
			// 
			// sendassignment_button
			// 
			sendassignment_button.BackColor = Color.Teal;
			sendassignment_button.FlatAppearance.BorderSize = 0;
			sendassignment_button.FlatStyle = FlatStyle.Flat;
			sendassignment_button.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
			sendassignment_button.ForeColor = Color.White;
			sendassignment_button.Location = new Point(454, 600);
			sendassignment_button.Name = "sendassignment_button";
			sendassignment_button.Size = new Size(386, 34);
			sendassignment_button.TabIndex = 8;
			sendassignment_button.Text = "Send Assignment";
			sendassignment_button.UseVisualStyleBackColor = true;
			sendassignment_button.Click += sendassignment_button_Click;
			// 
			// attachfile_button
			// 
			attachfile_button.BackColor = Color.Teal;
			attachfile_button.FlatAppearance.BorderSize = 0;
			attachfile_button.FlatStyle = FlatStyle.Flat;
			attachfile_button.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
			attachfile_button.ForeColor = Color.White;
			attachfile_button.Location = new Point(106, 147);
			attachfile_button.Name = "attachfile_button";
			attachfile_button.Size = new Size(386, 34);
			attachfile_button.TabIndex = 7;
			attachfile_button.Text = "📎Attach Requirement";
			attachfile_button.UseVisualStyleBackColor = true;
			attachfile_button.Click += attachfile_button_Click;
			// 
			// assignemnttitle_box
			// 
			assignemnttitle_box.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
			assignemnttitle_box.Location = new Point(106, 112);
			assignemnttitle_box.Name = "assignemnttitle_box";
			assignemnttitle_box.PlaceholderText = "Assignment Title...";
			assignemnttitle_box.Size = new Size(386, 29);
			assignemnttitle_box.TabIndex = 4;
			// 
			// addassignmentback_button
			// 
			addassignmentback_button.BackColor = Color.DarkSlateGray;
			addassignmentback_button.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
			addassignmentback_button.ForeColor = Color.White;
			addassignmentback_button.Location = new Point(12, 10);
			addassignmentback_button.Name = "addassignmentback_button";
			addassignmentback_button.Size = new Size(95, 36);
			addassignmentback_button.TabIndex = 3;
			addassignmentback_button.Text = "⬅ Back";
			addassignmentback_button.UseVisualStyleBackColor = false;
			addassignmentback_button.Click += addassignmentback_button_Click;
			// 
			// asigneeslist
			// 
			asigneeslist.BackColor = Color.Teal;
			asigneeslist.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
			asigneeslist.FormattingEnabled = true;
			asigneeslist.HorizontalScrollbar = true;
			asigneeslist.ItemHeight = 21;
			asigneeslist.Items.AddRange(new object[] { "Asignees:" });
			asigneeslist.Location = new Point(878, 112);
			asigneeslist.Name = "asigneeslist";
			asigneeslist.Size = new Size(337, 424);
			asigneeslist.TabIndex = 0;
			// 
			// addassignment_button
			// 
			addassignment_button.Anchor = AnchorStyles.Top;
			addassignment_button.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
			addassignment_button.Location = new Point(533, 12);
			addassignment_button.Name = "addassignment_button";
			addassignment_button.Size = new Size(156, 46);
			addassignment_button.TabIndex = 0;
			addassignment_button.Text = "Add Assignment";
			addassignment_button.UseVisualStyleBackColor = true;
			addassignment_button.Click += addassignment_button_Click;
			// 
			// seeAssignments_button
			// 
			seeAssignments_button.Anchor = AnchorStyles.Top;
			seeAssignments_button.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
			seeAssignments_button.Location = new Point(695, 12);
			seeAssignments_button.Name = "seeAssignments_button";
			seeAssignments_button.Size = new Size(156, 46);
			seeAssignments_button.TabIndex = 2;
			seeAssignments_button.Text = "See Assignments";
			seeAssignments_button.UseVisualStyleBackColor = true;
			seeAssignments_button.Click += seeAssignments_button_Click;
			// 
			// seeAssignments_panel
			// 
			seeAssignments_panel.Anchor = AnchorStyles.Top;
			seeAssignments_panel.BackColor = Color.DarkSlateGray;
			seeAssignments_panel.Controls.Add(aiCheckSubmission_button);
			seeAssignments_panel.Controls.Add(downloadSubmission_button);
			seeAssignments_panel.Controls.Add(submissionsDataGridView);
			seeAssignments_panel.Controls.Add(assignmentsListBox);
			seeAssignments_panel.Controls.Add(seeassignmentsback_button);
			seeAssignments_panel.Location = new Point(131, 120);
			seeAssignments_panel.Name = "seeAssignments_panel";
			seeAssignments_panel.Size = new Size(1280, 720);
			seeAssignments_panel.TabIndex = 3;
			// 
			// aiCheckSubmission_button
			// 
			aiCheckSubmission_button.Location = new Point(945, 558);
			aiCheckSubmission_button.Name = "aiCheckSubmission_button";
			aiCheckSubmission_button.Size = new Size(139, 28);
			aiCheckSubmission_button.TabIndex = 8;
			aiCheckSubmission_button.Text = "AI-Detect Submission";
			aiCheckSubmission_button.UseVisualStyleBackColor = true;
			aiCheckSubmission_button.Click += aiCheckSubmission_button_Click;
			// 
			// downloadSubmission_button
			// 
			downloadSubmission_button.Location = new Point(1090, 558);
			downloadSubmission_button.Name = "downloadSubmission_button";
			downloadSubmission_button.Size = new Size(139, 28);
			downloadSubmission_button.TabIndex = 7;
			downloadSubmission_button.Text = "Download Submission";
			downloadSubmission_button.UseVisualStyleBackColor = true;
			downloadSubmission_button.Click += downloadSubmission_button_Click;
			// 
			// submissionsDataGridView
			// 
			submissionsDataGridView.BackgroundColor = Color.CadetBlue;
			submissionsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			submissionsDataGridView.Location = new Point(427, 112);
			submissionsDataGridView.Name = "submissionsDataGridView";
			submissionsDataGridView.RowTemplate.Height = 25;
			submissionsDataGridView.Size = new Size(813, 484);
			submissionsDataGridView.TabIndex = 6;
			submissionsDataGridView.CellEndEdit += submissionsDataGridView_CellEndEdit;
			// 
			// assignmentsListBox
			// 
			assignmentsListBox.BackColor = Color.Teal;
			assignmentsListBox.ForeColor = Color.White;
			assignmentsListBox.FormattingEnabled = true;
			assignmentsListBox.ItemHeight = 15;
			assignmentsListBox.Location = new Point(12, 112);
			assignmentsListBox.Name = "assignmentsListBox";
			assignmentsListBox.Size = new Size(409, 484);
			assignmentsListBox.TabIndex = 5;
			assignmentsListBox.SelectedIndexChanged += assignmentsListBox_SelectedIndexChanged;
			// 
			// seeassignmentsback_button
			// 
			seeassignmentsback_button.BackColor = Color.DarkSlateGray;
			seeassignmentsback_button.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
			seeassignmentsback_button.ForeColor = Color.White;
			seeassignmentsback_button.Location = new Point(3, 5);
			seeassignmentsback_button.Name = "seeassignmentsback_button";
			seeassignmentsback_button.Size = new Size(95, 36);
			seeassignmentsback_button.TabIndex = 4;
			seeassignmentsback_button.Text = "⬅ Back";
			seeassignmentsback_button.UseVisualStyleBackColor = false;
			seeassignmentsback_button.Click += seeassignmentsback_button_Click;
			// 
			// aiDetector_button
			// 
			aiDetector_button.Anchor = AnchorStyles.Top;
			aiDetector_button.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
			aiDetector_button.Location = new Point(857, 12);
			aiDetector_button.Name = "aiDetector_button";
			aiDetector_button.Size = new Size(156, 46);
			aiDetector_button.TabIndex = 4;
			aiDetector_button.Text = "AI Detector";
			aiDetector_button.UseVisualStyleBackColor = true;
			aiDetector_button.Click += aiDetector_button_Click;
			// 
			// MainAppFormAcademic
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(51, 51, 51);
			ClientSize = new Size(1502, 921);
			Controls.Add(seeAssignments_panel);
			Controls.Add(aiDetector_button);
			Controls.Add(seeAssignments_button);
			Controls.Add(addassignment_button);
			Controls.Add(addassignment_panel);
			Name = "MainAppFormAcademic";
			Text = "MainAppFormAcademic";
			addassignment_panel.ResumeLayout(false);
			addassignment_panel.PerformLayout();
			seeAssignments_panel.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)submissionsDataGridView).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}


		#endregion


		private void AdjustColorScheme()
		{

			this.BackColor = Color.FromArgb(51, 51, 51); // Dark grey

			// Panels
			addassignment_panel.BackColor = Color.FromArgb(28, 28, 28); // Darker grey
			seeAssignments_panel.BackColor = Color.FromArgb(28, 28, 28); // Darker grey

			// ListBoxes
			asigneeslist.BackColor = Color.FromArgb(66, 66, 66); // Lighter grey
			studentListBox.BackColor = Color.FromArgb(66, 66, 66); // Lighter grey
			assignmentsListBox.BackColor = Color.FromArgb(66, 66, 66); // Lighter grey
			asigneeslist.ForeColor = Color.FromArgb(245, 245, 245); // Light grey
			studentListBox.ForeColor = Color.FromArgb(245, 245, 245); // Light grey
			assignmentsListBox.ForeColor = Color.FromArgb(245, 245, 245); // Light grey

			// Buttons
			CustomizeButton(addassignment_button);
			CustomizeButton(addassignmentback_button);
			CustomizeButton(sendassignment_button);
			CustomizeButton(attachfile_button);
			CustomizeButton(seeAssignments_button);
			CustomizeButton(seeassignmentsback_button);
			CustomizeButton(downloadSubmission_button);
			CustomizeButton(aiDetector_button);
			CustomizeButton(aiCheckSubmission_button);

			// TextBoxes
			assignemnttitle_box.BackColor = Color.FromArgb(66, 66, 66); // Lighter grey
			assignemnttitle_box.ForeColor = Color.FromArgb(245, 245, 245); // Light grey
			assignemnttitle_box.BorderStyle = BorderStyle.FixedSingle;

			// Labels
			pathLabel.ForeColor = Color.FromArgb(245, 245, 245); // Light grey
			chooseStudents_label.ForeColor = Color.FromArgb(245, 245, 245); // Light grey

			// DataGridView
			submissionsDataGridView.BackgroundColor = Color.FromArgb(66, 66, 66); // Lighter grey
			submissionsDataGridView.ForeColor = Color.FromArgb(245, 245, 245); // Light grey
			submissionsDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 51, 51); // Dark grey
			submissionsDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(245, 245, 245); // Light grey
			submissionsDataGridView.EnableHeadersVisualStyles = false;

		}

		private void CustomizeButton(Button btn)
		{
			btn.BackColor = Color.FromArgb(77, 182, 172);
			btn.ForeColor = Color.FromArgb(245, 245, 245);
			btn.FlatStyle = FlatStyle.Flat;
			btn.FlatAppearance.BorderSize = 0;
			btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 137, 123);
		}

		private void CustomizeTextUI()
		{
			Font listBoxFont = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
			asigneeslist.Font = listBoxFont;
			studentListBox.Font = listBoxFont;
			assignmentsListBox.Font = listBoxFont;


			submissionsDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
			submissionsDataGridView.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
			submissionsDataGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			submissionsDataGridView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			submissionsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			submissionsDataGridView.ForeColor = Color.Black;
			submissionsDataGridView.RowTemplate.Height = 30;
		}



		private Panel addassignment_panel;
		private ListBox asigneeslist;
		private Button addassignment_button;
		private Button addassignmentback_button;
		private TextBox assignemnttitle_box;
		private Button sendassignment_button;
		private Button attachfile_button;
		private Label pathLabel;
		private Button seeAssignments_button;
		private Panel seeAssignments_panel;
		private Button seeassignmentsback_button;
		private ListBox assignmentsListBox;
		private DataGridView submissionsDataGridView;
		private Button downloadSubmission_button;
		private Label chooseStudents_label;
		private ListBox studentListBox;
		private Button aiDetector_button;
		private Button aiCheckSubmission_button;
	}
}