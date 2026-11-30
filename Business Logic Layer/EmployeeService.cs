using ChoigoPayrollSystem.Classes;
using ChoigoPayrollSystem.Data_Access_Layer;
using ChoigoPayrollSystem.Employee;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ChoigoPayrollSystem.Business_Logic_Layer
{
    public class EmployeeService
    {
        private readonly EmployeeRepository _employeeRepository;
        private readonly EmployeeQRCodeRepository _employeeQRCodeRepository;
        private readonly GlobalSettingsRepository _globalSettingsRepository;
        private readonly EmailService _emailService;

        public EmployeeService()
        {
            _employeeRepository = new EmployeeRepository();
            _employeeQRCodeRepository = new EmployeeQRCodeRepository();
            _globalSettingsRepository = new GlobalSettingsRepository();
            _emailService = new EmailService();
        }

        public DataTable SearchEmployees(string searchText)
        {
            return _employeeRepository.SearchEmployees(searchText);
        }

        public DataTable LoadEmployees()
        {
            return _employeeRepository.GetEmployees();
        }

        public void LoadEmployeeRecord(int employeeID)
        {
            _employeeRepository.ReadEmployee(employeeID);
        }

        public DataTable LoadEmployeePositions()
        {
            return _employeeRepository.GetPositions();
        }

        public DataTable LoadEmployeeShifts()
        {
            DataTable dataTable = _globalSettingsRepository.GetShifts();

            dataTable.Columns.Add("DisplayText", typeof(string));

            foreach (DataRow row in dataTable.Rows)
            {
                row["DisplayText"] = row["Description"].ToString() + " = (" + row["RequiredTimeIn"].ToString() + " to " + row["RequiredTimeOut"].ToString() + ")";
            }

            return dataTable;
        }

        public DataTable LoadRates()
        {
            DataTable dataTable = _globalSettingsRepository.GetRates();
            dataTable.Columns.Add("DisplayText", typeof(string));

            foreach (DataRow row in dataTable.Rows)
            {
                row["DisplayText"] = row["Description"].ToString() + " = " + row["HourlyRate"].ToString();
            }

            return dataTable;
        }

        public void SaveEmployee(int employeeID, string firstName, string middleName, string lastName, string gender, string contactNumber, string address, string email, int positionID, int shiftID, int rateID, string picturePath, bool pressed, string task, Panel pID)
        {
            if (task.Equals("Add"))
            {
                int currentEmployeeID = _employeeRepository.CreateEmployee(firstName, middleName, lastName, gender, contactNumber, address, email, picturePath, positionID, shiftID, rateID);
            }
            else
            {
                _employeeRepository.UpdateEmployee(employeeID, firstName, middleName, lastName, gender, contactNumber, address, email, positionID, shiftID, rateID, picturePath);
            }
            
            if (pressed)
            {
                if (_employeeQRCodeRepository.CheckQRCodeByID(employeeID) == false)
                {
                    _employeeQRCodeRepository.CreateQRCode(employeeID);
                    _emailService.SendEmployeeID(email, SavePanel(pID));
                }
                else
                {
                    _employeeQRCodeRepository.UpdateQRCode(employeeID);
                    _emailService.SendEmployeeID(email, SavePanel(pID));
                }
            } 
        }

        public void RemoveEmployee(int employeeID)
        {
            _employeeRepository.DeleteEmployee(employeeID);
        }

        public Bitmap SavePanel(Panel pID)
        {
            Bitmap bitmap = new Bitmap(pID.Width, pID.Height);

            using (MemoryStream ms = new MemoryStream())
            {
                pID.DrawToBitmap(bitmap, new Rectangle(0, 0, pID.Width, pID.Height));
                bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                ms.Position = 0;
                return bitmap;
            }
        }
    }
}
