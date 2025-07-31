using DevExpress.XtraReports.UI;
using ProductSalesReportingTool.DataAccess;
using ProductSalesReportingTool.Dtos;
using ProductSalesReportingTool.Reports;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProductSalesReportingTool.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            //set default
            dtpStartDate.Value = new DateTime(2024, 6, 1);
            dtpEndDate.Value = DateTime.Now;
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            var saleData = new SalesData();
            var startDate = dtpStartDate.Value;
            var endDate = dtpEndDate.Value;

            List<SaleDto> sales = null; // Fix 1: Declare outside try

            try
            {
                sales = saleData.GetSalesByDateRange(startDate, endDate);
                if (sales.Count == 0)
                {
                    MessageBox.Show("No sales data found for the selected date range.", "No Results", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while generating the report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var report = new SalesReport(); 
            report.DataSource = sales;

            // Show the report using the ReportPrintTool
            var printTool = new ReportPrintTool(report);
            printTool.ShowPreviewDialog();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        }
    }
}
