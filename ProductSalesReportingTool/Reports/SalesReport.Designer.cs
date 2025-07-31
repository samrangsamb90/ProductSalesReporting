namespace ProductSalesReportingTool.Reports
{
    public partial class SalesReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            DevExpress.XtraReports.UI.XRSummary xrSummary1 = new DevExpress.XtraReports.UI.XRSummary();
            DevExpress.XtraReports.UI.XRSummary xrSummary2 = new DevExpress.XtraReports.UI.XRSummary();
            DevExpress.XtraReports.UI.XRSummary xrSummary3 = new DevExpress.XtraReports.UI.XRSummary();
            DevExpress.XtraReports.UI.XRSummary xrSummary4 = new DevExpress.XtraReports.UI.XRSummary();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.GroupHeader1 = new DevExpress.XtraReports.UI.GroupHeaderBand();
            this.GroupFooter1 = new DevExpress.XtraReports.UI.GroupFooterBand();
            this.ReportFooter = new DevExpress.XtraReports.UI.ReportFooterBand();
            this.labelProductName = new DevExpress.XtraReports.UI.XRLabel();
            this.detailTable = new DevExpress.XtraReports.UI.XRTable();
            this.detailTableRow = new DevExpress.XtraReports.UI.XRTableRow();
            this.cellSaleDate = new DevExpress.XtraReports.UI.XRTableCell();
            this.cellQuantity = new DevExpress.XtraReports.UI.XRTableCell();
            this.cellUnitPrice = new DevExpress.XtraReports.UI.XRTableCell();
            this.cellTotal = new DevExpress.XtraReports.UI.XRTableCell();
            this.labelTotalQuantity = new DevExpress.XtraReports.UI.XRLabel();
            this.labelTotalRevenue = new DevExpress.XtraReports.UI.XRLabel();
            this.labelGrandTotalQuantity = new DevExpress.XtraReports.UI.XRLabel();
            this.labelGrandTotalRevenue = new DevExpress.XtraReports.UI.XRLabel();
            this.labelTotalQuantityValue = new DevExpress.XtraReports.UI.XRLabel();
            this.labelTotalRevenueValue = new DevExpress.XtraReports.UI.XRLabel();
            this.labelGrandTotalQuantityValue = new DevExpress.XtraReports.UI.XRLabel();
            this.labelGrandTotalRevenueValue = new DevExpress.XtraReports.UI.XRLabel();
            this.objectDataSource1 = new DevExpress.DataAccess.ObjectBinding.ObjectDataSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.detailTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.objectDataSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // TopMargin
            // 
            this.TopMargin.Name = "TopMargin";
            // 
            // BottomMargin
            // 
            this.BottomMargin.Name = "BottomMargin";
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.detailTable});
            this.Detail.HeightF = 25F;
            this.Detail.Name = "Detail";
            // 
            // GroupHeader1
            // 
            this.GroupHeader1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.labelProductName});
            this.GroupHeader1.GroupFields.AddRange(new DevExpress.XtraReports.UI.GroupField[] {
            new DevExpress.XtraReports.UI.GroupField("ProductCode", DevExpress.XtraReports.UI.XRColumnSortOrder.Ascending)});
            this.GroupHeader1.HeightF = 23F;
            this.GroupHeader1.Name = "GroupHeader1";
            // 
            // GroupFooter1
            // 
            this.GroupFooter1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.labelTotalQuantity,
            this.labelTotalRevenue,
            this.labelTotalQuantityValue,
            this.labelTotalRevenueValue});
            this.GroupFooter1.HeightF = 46F;
            this.GroupFooter1.Name = "GroupFooter1";
            // 
            // ReportFooter
            // 
            this.ReportFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.labelGrandTotalQuantity,
            this.labelGrandTotalRevenue,
            this.labelGrandTotalQuantityValue,
            this.labelGrandTotalRevenueValue});
            this.ReportFooter.HeightF = 50F;
            this.ReportFooter.Name = "ReportFooter";
            // 
            // labelProductName
            // 
            this.labelProductName.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[ProductName]")});
            this.labelProductName.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.labelProductName.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.labelProductName.Name = "labelProductName";
            this.labelProductName.SizeF = new System.Drawing.SizeF(650F, 23F);
            this.labelProductName.Text = "labelProductName";
            // 
            // detailTable
            // 
            this.detailTable.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.detailTable.Name = "detailTable";
            this.detailTable.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.detailTableRow});
            this.detailTable.SizeF = new System.Drawing.SizeF(650F, 25F);
            // 
            // detailTableRow
            // 
            this.detailTableRow.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.cellSaleDate,
            this.cellQuantity,
            this.cellUnitPrice,
            this.cellTotal});
            this.detailTableRow.Name = "detailTableRow";
            this.detailTableRow.Weight = 11.5D;
            // 
            // cellSaleDate
            // 
            this.cellSaleDate.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[SaleDate]")});
            this.cellSaleDate.Name = "cellSaleDate";
            this.cellSaleDate.TextFormatString = "{0:yyyy-MM-dd}";
            this.cellSaleDate.Weight = 0.2857142857142857D;
            // 
            // cellQuantity
            // 
            this.cellQuantity.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Quantity]")});
            this.cellQuantity.Name = "cellQuantity";
            this.cellQuantity.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            this.cellQuantity.Weight = 0.2857142857142857D;
            // 
            // cellUnitPrice
            // 
            this.cellUnitPrice.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[UnitPrice]")});
            this.cellUnitPrice.Name = "cellUnitPrice";
            this.cellUnitPrice.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            this.cellUnitPrice.TextFormatString = "{0:c2}";
            this.cellUnitPrice.Weight = 0.2857142857142857D;
            // 
            // cellTotal
            // 
            this.cellTotal.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Total]")});
            this.cellTotal.Name = "cellTotal";
            this.cellTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            this.cellTotal.TextFormatString = "{0:c2}";
            this.cellTotal.Weight = 0.2857142857142857D;
            // 
            // labelTotalQuantity
            // 
            this.labelTotalQuantity.LocationFloat = new DevExpress.Utils.PointFloat(350F, 0F);
            this.labelTotalQuantity.Name = "labelTotalQuantity";
            this.labelTotalQuantity.SizeF = new System.Drawing.SizeF(150F, 23F);
            this.labelTotalQuantity.Text = "Total Quantity:";
            this.labelTotalQuantity.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // labelTotalRevenue
            // 
            this.labelTotalRevenue.LocationFloat = new DevExpress.Utils.PointFloat(350F, 23F);
            this.labelTotalRevenue.Name = "labelTotalRevenue";
            this.labelTotalRevenue.SizeF = new System.Drawing.SizeF(150F, 23F);
            this.labelTotalRevenue.Text = "Total Revenue:";
            this.labelTotalRevenue.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // labelTotalQuantityValue
            // 
            this.labelTotalQuantityValue.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "sumSum([Quantity])")});
            this.labelTotalQuantityValue.LocationFloat = new DevExpress.Utils.PointFloat(500F, 0F);
            this.labelTotalQuantityValue.Name = "labelTotalQuantityValue";
            this.labelTotalQuantityValue.SizeF = new System.Drawing.SizeF(150F, 23F);
            xrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
            this.labelTotalQuantityValue.Summary = xrSummary1;
            // 
            // labelTotalRevenueValue
            // 
            this.labelTotalRevenueValue.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "sumSum([Total])")});
            this.labelTotalRevenueValue.LocationFloat = new DevExpress.Utils.PointFloat(500F, 23F);
            this.labelTotalRevenueValue.Name = "labelTotalRevenueValue";
            this.labelTotalRevenueValue.SizeF = new System.Drawing.SizeF(150F, 23F);
            xrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
            this.labelTotalRevenueValue.Summary = xrSummary2;
            this.labelTotalRevenueValue.TextFormatString = "{0:c2}";
            // 
            // labelGrandTotalQuantity
            // 
            this.labelGrandTotalQuantity.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.labelGrandTotalQuantity.LocationFloat = new DevExpress.Utils.PointFloat(350F, 0F);
            this.labelGrandTotalQuantity.Name = "labelGrandTotalQuantity";
            this.labelGrandTotalQuantity.SizeF = new System.Drawing.SizeF(150F, 23F);
            this.labelGrandTotalQuantity.Text = "Grand Total Quantity:";
            this.labelGrandTotalQuantity.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // labelGrandTotalRevenue
            // 
            this.labelGrandTotalRevenue.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.labelGrandTotalRevenue.LocationFloat = new DevExpress.Utils.PointFloat(350F, 23F);
            this.labelGrandTotalRevenue.Name = "labelGrandTotalRevenue";
            this.labelGrandTotalRevenue.SizeF = new System.Drawing.SizeF(150F, 23F);
            this.labelGrandTotalRevenue.Text = "Grand Total Revenue:";
            this.labelGrandTotalRevenue.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // labelGrandTotalQuantityValue
            // 
            this.labelGrandTotalQuantityValue.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "sumSum([Quantity])")});
            this.labelGrandTotalQuantityValue.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.labelGrandTotalQuantityValue.LocationFloat = new DevExpress.Utils.PointFloat(500F, 0F);
            this.labelGrandTotalQuantityValue.Name = "labelGrandTotalQuantityValue";
            this.labelGrandTotalQuantityValue.SizeF = new System.Drawing.SizeF(150F, 23F);
            xrSummary3.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
            this.labelGrandTotalQuantityValue.Summary = xrSummary3;
            // 
            // labelGrandTotalRevenueValue
            // 
            this.labelGrandTotalRevenueValue.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "sumSum([Total])")});
            this.labelGrandTotalRevenueValue.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.labelGrandTotalRevenueValue.LocationFloat = new DevExpress.Utils.PointFloat(500F, 23F);
            this.labelGrandTotalRevenueValue.Name = "labelGrandTotalRevenueValue";
            this.labelGrandTotalRevenueValue.SizeF = new System.Drawing.SizeF(150F, 23F);
            xrSummary4.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
            this.labelGrandTotalRevenueValue.Summary = xrSummary4;
            this.labelGrandTotalRevenueValue.TextFormatString = "{0:c2}";
            // 
            // objectDataSource1
            // 
            this.objectDataSource1.DataSource = typeof(ProductSalesReportingTool.Dtos.SaleDto);
            this.objectDataSource1.Name = "objectDataSource1";
            // 
            // SalesReport
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.TopMargin,
            this.BottomMargin,
            this.Detail,
            this.GroupHeader1,
            this.GroupFooter1,
            this.ReportFooter});
            this.ComponentStorage.AddRange(new System.ComponentModel.IComponent[] {
            this.objectDataSource1});
            this.DataSource = this.objectDataSource1;
            this.Font = new System.Drawing.Font("Arial", 9.75F);
            this.Version = "21.2";
            ((System.ComponentModel.ISupportInitialize)(this.detailTable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.objectDataSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.XRTable detailTable;
        private DevExpress.XtraReports.UI.XRTableRow detailTableRow;
        private DevExpress.XtraReports.UI.XRTableCell cellSaleDate;
        private DevExpress.XtraReports.UI.XRTableCell cellQuantity;
        private DevExpress.XtraReports.UI.XRTableCell cellUnitPrice;
        private DevExpress.XtraReports.UI.XRTableCell cellTotal;
        private DevExpress.DataAccess.ObjectBinding.ObjectDataSource objectDataSource1;
        private DevExpress.XtraReports.UI.GroupHeaderBand GroupHeader1;
        private DevExpress.XtraReports.UI.XRLabel labelProductName;
        private DevExpress.XtraReports.UI.GroupFooterBand GroupFooter1;
        private DevExpress.XtraReports.UI.XRLabel labelTotalQuantity;
        private DevExpress.XtraReports.UI.XRLabel labelTotalRevenue;
        private DevExpress.XtraReports.UI.XRLabel labelTotalQuantityValue;
        private DevExpress.XtraReports.UI.XRLabel labelTotalRevenueValue;
        private DevExpress.XtraReports.UI.ReportFooterBand ReportFooter;
        private DevExpress.XtraReports.UI.XRLabel labelGrandTotalQuantity;
        private DevExpress.XtraReports.UI.XRLabel labelGrandTotalRevenue;
        private DevExpress.XtraReports.UI.XRLabel labelGrandTotalQuantityValue;
        private DevExpress.XtraReports.UI.XRLabel labelGrandTotalRevenueValue;
    }
}