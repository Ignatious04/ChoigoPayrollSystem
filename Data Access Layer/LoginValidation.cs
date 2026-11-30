using ChoigoPayrollSystem.Classes;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChoigoPayrollSystem.Data_Access_Layer
{
    public class LoginValidation
    {
        private readonly AdminRepository _adminRepository;

        public LoginValidation()
        {
            _adminRepository = new AdminRepository();
        }

        public bool ValidateCredentials(string username, string password)
        {
            return _adminRepository.CheckCredentials(username, password);
        }
    }
}