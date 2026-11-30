using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChoigoPayrollSystem.Classes
{
    public class EmailService
    {
        MailMessage mail;
        SmtpClient smtp;

        public EmailService()
        {
            mail = new MailMessage();
            smtp = new SmtpClient("smtp.gmail.com");
        }

        public void SendEmployeeID(string email, Bitmap qrCodeImage)
        {
            try
            {
                mail.From = new MailAddress("m.a.ignacio04@gmail.com");
                mail.To.Add(email);
                mail.Subject = "DISTRIBUTION OF EMPLOYEE QR CODE";
                mail.Body = "Please do not show this to anyone but you:";

                using (MemoryStream ms = new MemoryStream())
                {
                    qrCodeImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    ms.Position = 0;
                    Attachment attachment = new Attachment(ms, "QRCode.png", "image/png");
                    mail.Attachments.Add(attachment);

                    smtp.Port = 587;
                    smtp.Credentials = new System.Net.NetworkCredential("m.a.ignacio04@gmail.com", "ycbv shwu kept lnjp");
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                    MessageBox.Show("Email sent!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
