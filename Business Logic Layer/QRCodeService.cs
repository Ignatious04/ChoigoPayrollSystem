using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Drawing;
using ZXing;
using System.IO;
using System.Security.Cryptography;

namespace ChoigoPayrollSystem.Classes
{
    public class QRCodeService
    {
        public Bitmap qrCodeGeneration()
        {
            BarcodeWriter barcodeWriter = new BarcodeWriter();
            barcodeWriter.Format = BarcodeFormat.QR_CODE;
            barcodeWriter.Options.Width = 500;
            barcodeWriter.Options.Height = 500;
            barcodeWriter.Options.Margin = 1;

            EmployeeEntity.QRCodeData = Guid.NewGuid().ToString("N").Substring(0, 10);

            Bitmap qrCodeImage = barcodeWriter.Write(EmployeeEntity.QRCodeData);

            using (MemoryStream ms = new MemoryStream())
            {
                qrCodeImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                ms.Position = 0;
                return qrCodeImage;
            }
        }
    }
}
