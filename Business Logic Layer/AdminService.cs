using ChoigoPayrollSystem.Data_Access_Layer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChoigoPayrollSystem.Business_Logic_Layer
{
    public class AdminService
    {
        private readonly AdminRepository _adminRepository;

        public AdminService()
        {
            _adminRepository = new AdminRepository();
        }

        public void LoadAdmin(int adminID)
        {
            _adminRepository.ReadAdmin(adminID);
        }

        public void SaveAccount(int adminID, string username, string password, string task)
        {
            if (task.Equals("Add"))
            {
                _adminRepository.CreateAdmin(username, password);
            }
            else
            {
                _adminRepository.UpdateAdmin(adminID, password);
            }
        }

        public bool ValidateAccount(string username)
        {
            return _adminRepository.CheckAccount(username);
        }
    }
}
