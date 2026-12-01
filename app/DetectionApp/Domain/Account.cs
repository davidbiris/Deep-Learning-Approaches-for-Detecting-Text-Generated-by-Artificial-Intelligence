using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DetectionApp.Domain
{
    public class Account
    {
        public string account_id { get; set; } = string.Empty;
        public string firstname { get; set; } = string.Empty;
        public string lastname { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string account_type { get; set; } = string.Empty;

        public Account(string _account_id, string _firstname, string _lastname, string _email, string _account_type)
        {
            account_id = _account_id;
            firstname = _firstname;
            lastname = _lastname;
            email = _email;
            account_type = _account_type;
        }
    }
}
