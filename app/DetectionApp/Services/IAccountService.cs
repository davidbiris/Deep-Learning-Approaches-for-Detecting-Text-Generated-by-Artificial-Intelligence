using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DetectionApp.Domain;

namespace DetectionApp.Services
{
    public interface IAccountService
	{
		Account GetAccountFromEmail(string email);
		bool ValidateLogin(string email, string password);
		int RegisterAccount(string email, string hashedPassword, string firstname, string lastname, string role);
	}
}
