using DetectionApp.Domain;
using DetectionApp.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DetectionApp.Services
{
    public class AccountService : IAccountService
	{
		private IAccountRepository accountRepository;
		public AccountService() { 
			accountRepository = new AccoutRepository();
		}

		public Account GetAccountFromEmail(string email)
		{
			return accountRepository.GetAccountFromEmail(email);
		}

		public int RegisterAccount(string email, string hashedPassword, string firstname, string lastname, string role)
		{
			Account account = new Account("", firstname, lastname, email, role);

			return accountRepository.RegisterAccount(account, hashedPassword);
		}

		public bool ValidateLogin(string email, string password)
		{
			return accountRepository.ValidateLogin(email, password);
		}
	}
}
