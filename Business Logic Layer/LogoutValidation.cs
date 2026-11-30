using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChoigoPayrollSystem.Business_Logic_Layer
{
    public static class LogoutValidation
    {
        private static bool _isSwitchingForm = false;
        private static bool _isLoggedOut = false;
        public static void ValidateLogout(bool pressed)
        {
            if (pressed == true)
            {
                _isLoggedOut = true;
            }
            
        }

        public static void SetIsSwitchingForm(bool isSwitchingForm)
        {
            _isSwitchingForm = isSwitchingForm;
        }

        public static bool IsSwitchingForm()
        {
            return _isSwitchingForm;
        }

        public static bool IsLoggedout()
        {
            return _isLoggedOut;
        }
    }
}
