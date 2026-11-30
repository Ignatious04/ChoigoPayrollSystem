using ChoigoPayrollSystem.Classes;
using ChoigoPayrollSystem.Data_Access_Layer;
using ChoigoPayrollSystem.Entities;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.draw;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using ZXing.OneD;

namespace ChoigoPayrollSystem.Business_Logic_Layer
{
    public class ReportsService
    {
        private readonly PayrollRepository _payrollRepository;
        private readonly PayrollPeriodRepository _payrollPeriodRepository;
        private readonly PayslipRepository _payslipRepository;
        public ReportsService()
        {
            _payrollRepository = new PayrollRepository();
            _payrollPeriodRepository = new PayrollPeriodRepository();
            _payslipRepository = new PayslipRepository();
        }

        public DataTable LoadPayrollPeriods()
        {
            DataTable dataTable = _payrollPeriodRepository.ReadPayrollPeriods();

            dataTable.Columns.Add("DisplayText", typeof(string));

            foreach (DataRow row in dataTable.Rows)
            {
                row["DisplayText"] = row["StartDate"].ToString() + " to " + row["EndDate"].ToString();
            }

            return dataTable;
        }

        public DataTable LoadPayroll(int payrollPeriodID)
        {
            return _payrollRepository.GetPayroll(payrollPeriodID);
        }

        public DataTable LoadPayslips(int payrollPeriodID )
        {
            return _payslipRepository.ReadPayslips(payrollPeriodID);
        }

        public void LoadPayslipData(int payrollID)
        {
            PayslipEntity payslipEntity = _payrollRepository.GetPayslipData(payrollID);
            DateTime today = DateTime.Today;
            string pdfPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Payslip_" + payslipEntity.EmployeeName + "_" + today.ToString("MM-dd-yy") + ".pdf");
            GeneratePayslips(payslipEntity, pdfPath, today);
            _payslipRepository.CreatePayslips(payslipEntity, pdfPath);
        }

        public void GeneratePayslips(PayslipEntity payslipEntity, string filePath, DateTime today)
        {
            Document doc = new Document(PageSize.LETTER);
            PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
            doc.Open();

            doc.Add(new Paragraph("CHOIGO PAYROLL SYSTEM")
            { 
                Alignment = Element.ALIGN_CENTER 
            });
            doc.Add(new Paragraph("Payslip for: " + payslipEntity.EmployeeName));
            doc.Add(new Paragraph("Cutoff: " + payslipEntity.StartDate.ToString("MMMM dd, yyyy") + " to " + payslipEntity.EndDate.ToString("MMMM dd, yyyy")));
            doc.Add(new Paragraph("Paydate: " + payslipEntity.PayDate.ToString("MMMM dd, yyyy")));
            doc.Add(new Paragraph("Employee ID: " + payslipEntity.EmployeeID));
            doc.Add(new Paragraph("Position: " + payslipEntity.Position));

            doc.Add(new Paragraph("SUMMARY: "));
            PdfPTable summaryTable = new PdfPTable(2);
            summaryTable.SpacingBefore = 15f;
            summaryTable.AddCell("Basic Pay");
            summaryTable.AddCell(payslipEntity.GrossPay.ToString());
            summaryTable.AddCell("Overtime Pay");
            summaryTable.AddCell(payslipEntity.TotalOvertimePay.ToString(""));
            summaryTable.AddCell("SSS");
            summaryTable.AddCell(payslipEntity.SSS.ToString());
            summaryTable.AddCell("PhilHealth");
            summaryTable.AddCell(payslipEntity.PhilHealth.ToString());
            summaryTable.AddCell("Pag-IBIG");
            summaryTable.AddCell(payslipEntity.PagIBIG.ToString());
            summaryTable.AddCell("Total Deductions");
            summaryTable.AddCell(payslipEntity.TotalDeductions.ToString(""));
            summaryTable.AddCell("Net Pay");
            summaryTable.AddCell(payslipEntity.NetPay.ToString(""));
            doc.Add(summaryTable);

            LineSeparator line = new LineSeparator(1f, 100f, BaseColor.BLACK, Element.ALIGN_CENTER, -1);
            doc.Add(new Chunk(line));

            doc.Add(new Paragraph("DETAILS: "));
            PdfPTable detailsTable = new PdfPTable(2);
            detailsTable.SpacingBefore = 15f;
            detailsTable.WidthPercentage = 80;
            detailsTable.AddCell("Hourly Rate");
            detailsTable.AddCell(payslipEntity.HourlyRate.ToString());
            detailsTable.AddCell("Regular Hours");
            detailsTable.AddCell(payslipEntity.TotalRegularHours.ToString());
            detailsTable.AddCell("Overtime Hours");
            detailsTable.AddCell(payslipEntity.TotalOvertimeHours.ToString());
            doc.Add(detailsTable);

            doc.Add(new Paragraph("Date Generated: " + today.ToString("MMMM dd, yyyy")));
            doc.Close();
        }

        public void OpenPayslip(string filePath)
        {
            Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
        }
    }
}
