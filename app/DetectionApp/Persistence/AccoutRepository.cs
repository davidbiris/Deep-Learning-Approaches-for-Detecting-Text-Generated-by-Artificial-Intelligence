using DetectionApp.Domain;
using DetectionApp.Utils;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DetectionApp.Repositories
{
    public class AccoutRepository : IAccountRepository
	{
		AppConfig config;

		public AccoutRepository()
		{
			config = new AppConfig();
		}

		public Account GetAccountFromEmail(string email)
		{
			string? account_id = "";
			string? firstName = "";
			string? lastName = "";
			string? accountType = "";

			string query = "SELECT account_id, first_name, last_name, account_type FROM accounts WHERE email = @Email";
			using (SqlConnection connection = new SqlConnection(config.ConnectionString))
			{
				SqlCommand command = new SqlCommand(query, connection);
				command.Parameters.AddWithValue("@Email", email);

				connection.Open();

				using (SqlDataReader reader = command.ExecuteReader())
				{
					if (reader.Read())
					{
						account_id = Convert.ToString(reader["account_id"]);
						firstName = Convert.ToString(reader["first_name"]);
						lastName = Convert.ToString(reader["last_name"]);
						accountType = Convert.ToString(reader["account_type"]);

						Account account = new Account(
						account_id != null ? account_id : "",
						firstName != null ? firstName : "",
						lastName != null ? lastName : "",
						email,
						accountType != null ? accountType : "");
						return account;
					}
				}
			}
			return new Account(
						account_id != null ? account_id : "",
						firstName != null ? firstName : "",
						lastName != null ? lastName : "",
						email,
						accountType != null ? accountType : "");
		}

		public bool ValidateLogin(string email, string password)
		{
			string query = "SELECT password FROM accounts WHERE email = @Email";

			using (SqlConnection connection = new SqlConnection(config.ConnectionString))
			{
				SqlCommand command = new SqlCommand(query, connection);
				command.Parameters.AddWithValue("@Email", email);


				connection.Open();
				var dbPassword = command.ExecuteScalar() as string;

				if (dbPassword == null)
				{
					return false;
				}

				string decryptedPassword = AesOperation.DecryptString(config.Key, dbPassword);

				return password == decryptedPassword;
			}
		}

		public int RegisterAccount(Account account, string hashedPassword)
		{
			using (SqlConnection connection = new SqlConnection(config.ConnectionString))
			{
				try
				{
					connection.Open();
				}
				catch (SqlException ex)
				{
					return 1;
				}
				catch (Exception ex)
				{
					return 2;
				}

				string query = "";
				string checkUniquenessQuery = "SELECT COUNT(*) FROM accounts WHERE email = @Email";

				if (account.account_type == "Student")
				{
					query = "INSERT INTO accounts (email, password, first_name, last_name, account_type) VALUES (@Email, @Password, @Firstname, @Lastname, 'student')";
				}
				else
				{
					query = "INSERT INTO accounts (email, password, first_name, last_name, account_type) VALUES (@Email, @Password, @Firstname, @Lastname, 'academic_staff')";
				}

				SqlCommand checkUniquenessCommand = new SqlCommand(checkUniquenessQuery, connection);
				checkUniquenessCommand.Parameters.AddWithValue("@Email", account.email);
				int count = (int)checkUniquenessCommand.ExecuteScalar();
				if (count > 0)
				{
					return 3;
				}


				SqlCommand command = new SqlCommand(query, connection);
				command.Parameters.AddWithValue("@Email", account.email);
				command.Parameters.AddWithValue("@Password", hashedPassword);
				command.Parameters.AddWithValue("@Firstname", account.firstname);
				command.Parameters.AddWithValue("@Lastname", account.lastname);
				command.ExecuteNonQuery();



				connection.Close();
			}
			return 0;
		}

	}
}
