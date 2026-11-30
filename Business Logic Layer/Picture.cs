using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChoigoPayrollSystem.Classes
{
    public class Picture
    {
        public string getPicture()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files (*.jpg; *.jpeg; *.png;)|*.jpg; *.jpeg; *.png;";
                ofd.Title = "Select a profile picture";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string imagePath = ofd.FileName;
                    SavePicturePath(imagePath);
                    return imagePath;
                }
                else 
                {
                    return null;
                }
            }
        }

        public void SavePicturePath(string imagePath)
        {
            string appImageFolder = Path.Combine(Application.StartupPath, "EmployeeImages");
            Directory.CreateDirectory(appImageFolder);
            string fileName = Path.GetFileName(imagePath);
            string destinationPath = Path.Combine(appImageFolder, fileName);
            File.Copy(imagePath, destinationPath, true);
            EmployeeEntity.PicturePath = Path.Combine("EmployeeImages", fileName);
        }
    }
}
