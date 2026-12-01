using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DetectionApp.Domain;

namespace DetectionApp.Repositories
{
    public interface IAccountRepository 
	{
		Account GetAccountFromEmail(string email);
		bool ValidateLogin(string email, string password);
		int RegisterAccount(Account account, string hashedPassword);
	}
}
