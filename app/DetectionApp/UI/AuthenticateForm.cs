using DetectionApp.Services;
using DetectionApp.Domain;
using DetectionApp.Utils;

namespace DetectionApp
{
    public partial class AuthenticateForm : Form
	{
		AppConfig config;
		IAccountService accountService;

		public AuthenticateForm()
		{
			InitializeComponent();
			CustomizeAuthenticateUI();
			ShowLogin();
			config = new AppConfig();
			accountService = new AccountService();
			this.WindowState = FormWindowState.Maximized;
		}

		private void email_login_input_TextChanged(object sender, EventArgs e)
		{

		}
		
		private void login_button_Click(object sender, EventArgs e)
		{
			string email = email_login_input.Text.Trim();
			string password = password_login_input.Text.Trim();

			if (!Utils.Utils.CheckLoginInputs(email, password))
			{
				MessageBox.Show("Check the inputs!");
				return;
			}

			if (!accountService.ValidateLogin(email, password))
			{
				MessageBox.Show("Incorrect credentials!");
				return;
			}

			Account account = accountService.GetAccountFromEmail(email);

			Hide();

			if (account.account_type == "student")
			{
				var mainAppForm = new MainAppFormStudent(account);

				mainAppForm.Closed += (s, args) => Close();
				mainAppForm.Show();
			}
			else
			{
				var mainAppForm = new MainAppFormAcademic(account);

				mainAppForm.Closed += (s, args) => Close();
				mainAppForm.Show();
			}
		}

		private void register_button_Click(object sender, EventArgs e)
		{
			string email = email_register_input.Text.Trim();
			string password = password_register_input.Text.Trim();
			string hashedPassword = AesOperation.EncryptString(config.Key, password);
			string firstname = firstname_register_input.Text.Trim();
			string lastname = lastname_register_input.Text.Trim();
			string role = chooserole_comboBox.Text.Trim();

			if (!Utils.Utils.CheckRegisterInputs(email, password, firstname, lastname, role))
			{
				MessageBox.Show("Check the inputs!");
				return;
			}

			int response = accountService.RegisterAccount(email, hashedPassword, firstname, lastname, role);

			if (response == 0)
				MessageBox.Show("You have registered successfully!");
			else if (response == 1)
				MessageBox.Show("There was a problem with the connection!");
			else if (response == 2)
				MessageBox.Show("There was a problem with the registration process!");
			else if (response == 3)
				MessageBox.Show("There already exists an account with this email address!");
		}

		private void gotoregister_link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			ShowRegister();
		}

		private void gotologin_link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			ShowLogin();
		}

		private void ShowLogin()
		{
			login_button.Show();
			email_login_input.Show();
			password_login_input.Show();
			gotoregister_link.Show();

			gotologin_link.Hide();
			register_button.Hide();
			email_register_input.Hide();
			password_register_input.Hide();
			lastname_register_input.Hide();
			firstname_register_input.Hide();
			chooserole_comboBox.Hide();
			chooserole_label.Hide();

			authenticate_text.Text = "Log In";
			gotoregister_label.Text = "Don't have an account? Register";
		}

		private void ShowRegister()
		{
			login_button.Hide();
			email_login_input.Hide();
			password_login_input.Hide();
			gotoregister_link.Hide();

			gotologin_link.Show();
			register_button.Show();
			email_register_input.Show();
			password_register_input.Show();
			lastname_register_input.Show();
			firstname_register_input.Show();
			chooserole_comboBox.Show();
			chooserole_label.Show();

			authenticate_text.Text = "Register";
			gotoregister_label.Text = "Already have an account? Login";
		}
	}
}