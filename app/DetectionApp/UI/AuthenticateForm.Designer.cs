namespace DetectionApp
{
	partial class AuthenticateForm
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			email_login_input = new TextBox();
			password_login_input = new TextBox();
			authenticate_text = new Label();
			login_button = new Button();
			gotoregister_label = new Label();
			gotoregister_link = new LinkLabel();
			gotologin_link = new LinkLabel();
			register_button = new Button();
			password_register_input = new TextBox();
			email_register_input = new TextBox();
			lastname_register_input = new TextBox();
			firstname_register_input = new TextBox();
			chooserole_comboBox = new ComboBox();
			chooserole_label = new Label();
			SuspendLayout();
			// 
			// email_login_input
			// 
			email_login_input.Anchor = AnchorStyles.Top;
			email_login_input.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
			email_login_input.Location = new Point(512, 199);
			email_login_input.Name = "email_login_input";
			email_login_input.PlaceholderText = "Email...";
			email_login_input.Size = new Size(181, 27);
			email_login_input.TabIndex = 1;
			email_login_input.TextChanged += email_login_input_TextChanged;
			// 
			// password_login_input
			// 
			password_login_input.Anchor = AnchorStyles.Top;
			password_login_input.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
			password_login_input.Location = new Point(512, 246);
			password_login_input.Name = "password_login_input";
			password_login_input.PasswordChar = '●';
			password_login_input.PlaceholderText = "Password...";
			password_login_input.Size = new Size(181, 27);
			password_login_input.TabIndex = 2;
			// 
			// authenticate_text
			// 
			authenticate_text.Anchor = AnchorStyles.Top;
			authenticate_text.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point);
			authenticate_text.Location = new Point(512, 131);
			authenticate_text.Name = "authenticate_text";
			authenticate_text.Size = new Size(181, 50);
			authenticate_text.TabIndex = 3;
			authenticate_text.Text = "Log In";
			authenticate_text.TextAlign = ContentAlignment.TopCenter;
			// 
			// login_button
			// 
			login_button.Anchor = AnchorStyles.Top;
			login_button.AutoSize = true;
			login_button.ForeColor = SystemColors.ControlText;
			login_button.Location = new Point(564, 349);
			login_button.Name = "login_button";
			login_button.Size = new Size(75, 25);
			login_button.TabIndex = 4;
			login_button.Text = "Log in";
			login_button.UseVisualStyleBackColor = true;
			login_button.Click += login_button_Click;
			// 
			// gotoregister_label
			// 
			gotoregister_label.Anchor = AnchorStyles.Top;
			gotoregister_label.AutoSize = true;
			gotoregister_label.Location = new Point(498, 399);
			gotoregister_label.Name = "gotoregister_label";
			gotoregister_label.Size = new Size(176, 15);
			gotoregister_label.TabIndex = 5;
			gotoregister_label.Text = "Don't have an account? Register";
			// 
			// gotoregister_link
			// 
			gotoregister_link.Anchor = AnchorStyles.Top;
			gotoregister_link.AutoSize = true;
			gotoregister_link.LinkColor = Color.Thistle;
			gotoregister_link.Location = new Point(673, 399);
			gotoregister_link.Name = "gotoregister_link";
			gotoregister_link.Size = new Size(30, 15);
			gotoregister_link.TabIndex = 7;
			gotoregister_link.TabStop = true;
			gotoregister_link.Text = "here";
			gotoregister_link.LinkClicked += gotoregister_link_LinkClicked;
			// 
			// gotologin_link
			// 
			gotologin_link.Anchor = AnchorStyles.Top;
			gotologin_link.AutoSize = true;
			gotologin_link.LinkColor = Color.Thistle;
			gotologin_link.Location = new Point(673, 399);
			gotologin_link.Name = "gotologin_link";
			gotologin_link.Size = new Size(30, 15);
			gotologin_link.TabIndex = 8;
			gotologin_link.TabStop = true;
			gotologin_link.Text = "here";
			gotologin_link.LinkClicked += gotologin_link_LinkClicked;
			// 
			// register_button
			// 
			register_button.Anchor = AnchorStyles.Top;
			register_button.AutoSize = true;
			register_button.ForeColor = SystemColors.ControlText;
			register_button.Location = new Point(564, 350);
			register_button.Name = "register_button";
			register_button.Size = new Size(75, 25);
			register_button.TabIndex = 9;
			register_button.Text = "Register";
			register_button.UseVisualStyleBackColor = true;
			register_button.Click += register_button_Click;
			// 
			// password_register_input
			// 
			password_register_input.Anchor = AnchorStyles.Top;
			password_register_input.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
			password_register_input.Location = new Point(400, 246);
			password_register_input.Name = "password_register_input";
			password_register_input.PasswordChar = '●';
			password_register_input.PlaceholderText = "Password...";
			password_register_input.Size = new Size(181, 27);
			password_register_input.TabIndex = 11;
			// 
			// email_register_input
			// 
			email_register_input.Anchor = AnchorStyles.Top;
			email_register_input.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
			email_register_input.Location = new Point(400, 199);
			email_register_input.Name = "email_register_input";
			email_register_input.PlaceholderText = "Email...";
			email_register_input.Size = new Size(181, 27);
			email_register_input.TabIndex = 10;
			// 
			// lastname_register_input
			// 
			lastname_register_input.Anchor = AnchorStyles.Top;
			lastname_register_input.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
			lastname_register_input.Location = new Point(624, 246);
			lastname_register_input.Name = "lastname_register_input";
			lastname_register_input.PlaceholderText = "Last Name...";
			lastname_register_input.Size = new Size(181, 27);
			lastname_register_input.TabIndex = 13;
			// 
			// firstname_register_input
			// 
			firstname_register_input.Anchor = AnchorStyles.Top;
			firstname_register_input.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
			firstname_register_input.Location = new Point(624, 199);
			firstname_register_input.Name = "firstname_register_input";
			firstname_register_input.PlaceholderText = "First Name...";
			firstname_register_input.Size = new Size(181, 27);
			firstname_register_input.TabIndex = 12;
			// 
			// chooserole_comboBox
			// 
			chooserole_comboBox.Anchor = AnchorStyles.Top;
			chooserole_comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
			chooserole_comboBox.FormattingEnabled = true;
			chooserole_comboBox.Items.AddRange(new object[] { "Student", "Academic Staff" });
			chooserole_comboBox.Location = new Point(604, 303);
			chooserole_comboBox.Name = "chooserole_comboBox";
			chooserole_comboBox.Size = new Size(121, 23);
			chooserole_comboBox.TabIndex = 14;
			// 
			// chooserole_label
			// 
			chooserole_label.Anchor = AnchorStyles.Top;
			chooserole_label.AutoSize = true;
			chooserole_label.Location = new Point(498, 306);
			chooserole_label.Name = "chooserole_label";
			chooserole_label.Size = new Size(100, 15);
			chooserole_label.TabIndex = 15;
			chooserole_label.Text = "Choose your role:";
			// 
			// AuthenticateForm
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.ActiveCaptionText;
			ClientSize = new Size(1231, 658);
			Controls.Add(chooserole_label);
			Controls.Add(chooserole_comboBox);
			Controls.Add(lastname_register_input);
			Controls.Add(firstname_register_input);
			Controls.Add(password_register_input);
			Controls.Add(email_register_input);
			Controls.Add(register_button);
			Controls.Add(gotologin_link);
			Controls.Add(gotoregister_link);
			Controls.Add(gotoregister_label);
			Controls.Add(login_button);
			Controls.Add(authenticate_text);
			Controls.Add(password_login_input);
			Controls.Add(email_login_input);
			ForeColor = SystemColors.ControlLightLight;
			Name = "AuthenticateForm";
			Text = "DetectAI";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private void CustomizeAuthenticateUI()
		{
			// Setting form background and text colors
			this.BackColor = Color.FromArgb(51, 51, 51); // Dark grey
			this.ForeColor = Color.FromArgb(245, 245, 245); // Light grey for general text

			// Text Inputs
			CustomizeTextBox(email_login_input);
			CustomizeTextBox(password_login_input);
			CustomizeTextBox(email_register_input);
			CustomizeTextBox(password_register_input);
			CustomizeTextBox(firstname_register_input);
			CustomizeTextBox(lastname_register_input);

			// Labels
			authenticate_text.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point);
			authenticate_text.ForeColor = Color.FromArgb(77, 182, 172); // Teal accent
			authenticate_text.BackColor = Color.Transparent;

			chooserole_label.ForeColor = Color.FromArgb(245, 245, 245); // Light grey
			gotoregister_label.ForeColor = Color.FromArgb(245, 245, 245); // Light grey

			// Buttons
			CustomizeButton(login_button);
			CustomizeButton(register_button);

			// ComboBox for Role Selection
			CustomizeComboBox(chooserole_comboBox);

			// LinkLabels
			CustomizeLinkLabel(gotoregister_link);
			CustomizeLinkLabel(gotologin_link);
		}

		private void CustomizeTextBox(TextBox textBox)
		{
			textBox.BackColor = Color.FromArgb(245, 245, 245); // Lighter grey
			textBox.ForeColor = Color.FromArgb(90, 90, 90); // Light grey
			textBox.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
			textBox.BorderStyle = BorderStyle.FixedSingle;
		}

		private void CustomizeButton(Button button)
		{
			button.BackColor = Color.FromArgb(77, 182, 172); // Teal accent
			button.ForeColor = Color.FromArgb(245, 245, 245); // Light grey
			button.FlatStyle = FlatStyle.Flat;
			button.FlatAppearance.BorderSize = 0;
			button.Font = new Font("Segoe UI", 10.75F, FontStyle.Bold, GraphicsUnit.Point); 
		}

		private void CustomizeComboBox(ComboBox comboBox)
		{
			comboBox.BackColor = Color.FromArgb(66, 66, 66); // Lighter grey
			comboBox.ForeColor = Color.FromArgb(245, 245, 245); // Light grey
			comboBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
			comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
			comboBox.SelectedIndex = 0;
		}

		private void CustomizeLinkLabel(LinkLabel linkLabel)
		{
			linkLabel.LinkColor = Color.FromArgb(77, 182, 172); // Teal accent
			linkLabel.ActiveLinkColor = Color.FromArgb(48, 108, 112); // A darker teal for clicked state
			linkLabel.VisitedLinkColor = Color.FromArgb(48, 108, 112); // Optional: different color if visited
			linkLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
		}



		private TextBox email_login_input;
		private TextBox password_login_input;
		private Label authenticate_text;
		private Button login_button;
		private Label gotoregister_label;
		private LinkLabel gotoregister_link;
		private LinkLabel gotologin_link;
		private Button register_button;
		private TextBox password_register_input;
		private TextBox email_register_input;
		private TextBox lastname_register_input;
		private TextBox firstname_register_input;
		private ComboBox chooserole_comboBox;
		private Label chooserole_label;
	}
}