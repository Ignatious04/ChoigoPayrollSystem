using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZXing;

namespace ChoigoPayrollSystem
{
    public class Scanner
    {
        private readonly BarcodeReader _reader;

        public Scanner()
        {
            _reader = new BarcodeReader
            {
                Options = { TryHarder = true }
            };
        }

        public string Scan(Bitmap frame)
        {
            if (frame == null) return null;

            Bitmap safeCopy = null;
            try
            {
                if (frame.Width <= 0 || frame.Height <= 0)
                {
                    return null;
                }
                   
                safeCopy = (Bitmap)frame.Clone();
                Result result = _reader.Decode(safeCopy);

                if (result != null)
                {
                    return result.Text;
                }
                else
                {
                    return null;
                }
            }
            catch
            {
                return null;
            }
            finally
            {
                safeCopy?.Dispose(); // ✅ Release memory to avoid leaks
            }
        }
    }
}
