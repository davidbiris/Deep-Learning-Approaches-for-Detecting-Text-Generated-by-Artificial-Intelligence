namespace DetectionApp
{
	partial class MainAppFormStudent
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
			components = new System.ComponentModel.Container();
			yourassignments_label = new Label();
			listViewAssignments = new ListView();
			AssignmentName = new ColumnHeader();
			AssignmentGrade = new ColumnHeader();
			AssignmentDetectionScore = new ColumnHeader();
			Status = new ColumnHeader();
			contextMenuStripForAssignments = new ContextMenuStrip(components);
			downloadItem = new ToolStripMenuItem();
			uploadItem = new ToolStripMenuItem();
			deleteItem = new ToolStripMenuItem();
			infolabel_assignments = new Label();
			aiDetector_button = new Button();
			contextMenuStripForAssignments.SuspendLayout();
			SuspendLayout();
			// 
			// yourassignments_label
			// 
			yourassignments_label.Anchor = AnchorStyles.Top;
			yourassignments_label.AutoSize = true;
			yourassignments_label.BackColor = SystemColors.ActiveCaptionText;
			yourassignments_label.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
			yourassignments_label.ForeColor = SystemColors.ButtonHighlight;
			yourassignments_label.Location = new Point(12, 110);
			yourassignments_label.Name = "yourassignments_label";
			yourassignments_label.Size = new Size(164, 25);
			yourassignments_label.TabIndex = 0;
			yourassignments_label.Text = "Your Assignments";
			// 
			// listViewAssignments
			// 
			listViewAssignments.Anchor = AnchorStyles.Top;
			listViewAssignments.BackColor = Color.DarkCyan;
			listViewAssignments.Columns.AddRange(new ColumnHeader[] { AssignmentName, AssignmentGrade, AssignmentDetectionScore, Status });
			listViewAssignments.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
			listViewAssignments.ForeColor = Color.White;
			listViewAssignments.Location = new Point(12, 138);
			listViewAssignments.Name = "listViewAssignments";
			listViewAssignments.Size = new Size(1240, 623);
			listViewAssignments.TabIndex = 1;
			listViewAssignments.UseCompatibleStateImageBehavior = false;
			listViewAssignments.View = View.Details;
			listViewAssignments.MouseClick += listViewAssignments_MouseClick;
			// 
			// AssignmentName
			// 
			AssignmentName.Text = " Assignment Name";
			AssignmentName.Width = 300;
			// 
			// AssignmentGrade
			// 
			AssignmentGrade.Text = "Assignment Grade";
			AssignmentGrade.Width = 300;
			// 
			// AssignmentDetectionScore
			// 
			AssignmentDetectionScore.Text = "Assignment Detection Score";
			AssignmentDetectionScore.Width = 300;
			// 
			// Status
			// 
			Status.Text = "Status";
			Status.Width = 300;
			// 
			// contextMenuStripForAssignments
			// 
			contextMenuStripForAssignments.Items.AddRange(new ToolStripItem[] { downloadItem, uploadItem, deleteItem });
			contextMenuStripForAssignments.Name = "contextMenuStripForAssignments";
			contextMenuStripForAssignments.Size = new Size(200, 70);
			contextMenuStripForAssignments.Opening += contextMenuStripForAssignments_Opening;
			// 
			// downloadItem
			// 
			downloadItem.Name = "downloadItem";
			downloadItem.Size = new Size(199, 22);
			downloadItem.Text = "Download Requirement";
			downloadItem.Click += DownloadRequirement_Click;
			// 
			// uploadItem
			// 
			uploadItem.Name = "uploadItem";
			uploadItem.Size = new Size(199, 22);
			uploadItem.Text = "Upload Solution";
			uploadItem.Click += UploadSolution_Click;
			// 
			// deleteItem
			// 
			deleteItem.Name = "deleteItem";
			deleteItem.Size = new Size(199, 22);
			deleteItem.Text = "Delete Submission";
			deleteItem.Click += deleteItem_Click;
			// 
			// infolabel_assignments
			// 
			infolabel_assignments.BackColor = Color.Teal;
			infolabel_assignments.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
			infolabel_assignments.ForeColor = Color.White;
			infolabel_assignments.Location = new Point(12, 19);
			infolabel_assignments.Name = "infolabel_assignments";
			infolabel_assignments.Size = new Size(295, 81);
			infolabel_assignments.TabIndex = 2;
			infolabel_assignments.Text = "Welcome! You can see all your assignments here!\r\nRight click an assignment to begin.\r\nFeel free to use the AI detector.\r\n";
			infolabel_assignments.TextAlign = ContentAlignment.MiddleLeft;
			// 
			// aiDetector_button
			// 
			aiDetector_button.Anchor = AnchorStyles.Top;
			aiDetector_button.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
			aiDetector_button.Location = new Point(1096, 36);
			aiDetector_button.Name = "aiDetector_button";
			aiDetector_button.Size = new Size(156, 46);
			aiDetector_button.TabIndex = 5;
			aiDetector_button.Text = "AI Detector";
			aiDetector_button.UseVisualStyleBackColor = true;
			aiDetector_button.Click += aiDetector_button_Click;
			// 
			// MainAppFormStudent
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.ActiveCaptionText;
			ClientSize = new Size(1264, 681);
			Controls.Add(aiDetector_button);
			Controls.Add(infolabel_assignments);
			Controls.Add(listViewAssignments);
			Controls.Add(yourassignments_label);
			Name = "MainAppFormStudent";
			Text = "MainAppFormStudent";
			Load += MainAppFormStudent_Load;
			contextMenuStripForAssignments.ResumeLayout(false);
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private void CustomizeStudentUI()
		{
			// General Background
			this.BackColor = Color.FromArgb(51, 51, 51); // Dark grey

			// Labels
			yourassignments_label.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
			yourassignments_label.ForeColor = Color.FromArgb(77, 182, 172); // Teal accent
			yourassignments_label.BackColor = Color.Transparent;

			// ListView
			listViewAssignments.BackColor = Color.FromArgb(66, 66, 66); // Lighter grey
			listViewAssignments.ForeColor = Color.FromArgb(245, 245, 245); // Light grey
			listViewAssignments.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
			listViewAssignments.BorderStyle = BorderStyle.FixedSingle;
			listViewAssignments.HeaderStyle = ColumnHeaderStyle.Nonclickable;
			listViewAssignments.FullRowSelect = true;

			// Highlighting selected item with an accent color
			listViewAssignments.OwnerDraw = true;
			listViewAssignments.DrawColumnHeader += (sender, e) => DrawColumnHeader(e, Color.FromArgb(245, 245, 245));
			listViewAssignments.DrawItem += (sender, e) => DrawItem(e);
			listViewAssignments.DrawSubItem += (sender, e) => DrawSubItem(e);

			// Context Menu Strip
			foreach (ToolStripMenuItem item in contextMenuStripForAssignments.Items)
			{
				CustomizeMenuStripItem(item);
			}

			CustomizeButton(aiDetector_button);
		}

		private void CustomizeMenuStripItem(ToolStripMenuItem item)
		{
			item.BackColor = Color.FromArgb(25, 25, 25); // Very dark grey
			item.ForeColor = Color.FromArgb(100, 100, 100); // Light grey
		}

		private void DrawColumnHeader(DrawListViewColumnHeaderEventArgs e, Color bgColor)
		{
			e.Graphics.FillRectangle(new SolidBrush(bgColor), e.Bounds);
			e.DrawText();
		}

		private void DrawItem(DrawListViewItemEventArgs e)
		{
			e.DrawDefault = true;
		}

		private void DrawSubItem(DrawListViewSubItemEventArgs e)
		{
			if (e.Item.Selected)
			{
				e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(77, 182, 172)), e.Bounds); // Teal background for selected item
				e.SubItem.ForeColor = Color.FromArgb(245, 245, 245); // Light grey text for contrast
			}
			else
			{
				e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(66, 66, 66)), e.Bounds);
				e.SubItem.ForeColor = Color.FromArgb(245, 245, 245);
			}
			e.DrawText();
		}

		private void CustomizeButton(Button btn)
		{
			btn.BackColor = Color.FromArgb(77, 182, 172);
			btn.ForeColor = Color.FromArgb(245, 245, 245);
			btn.FlatStyle = FlatStyle.Flat;
			btn.FlatAppearance.BorderSize = 0;
			btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 137, 123);
		}

		private Label yourassignments_label;
		private ListView listViewAssignments;
		private ColumnHeader AssignmentName;
		private ContextMenuStrip contextMenuStripForAssignments;
		private ToolStripMenuItem downloadItem;
		private ToolStripMenuItem uploadItem;
		private ColumnHeader AssignmentGrade;
		private ColumnHeader AssignmentDetectionScore;
		private ColumnHeader Status;
		private ToolStripMenuItem deleteItem;
		private Label infolabel_assignments;
		private Button aiDetector_button;
	}
}