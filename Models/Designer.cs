namespace BloodBankManagementSystem.Forms
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Button btnDonorReport;
        private System.Windows.Forms.Button btnStockReport;
        private System.Windows.Forms.Button btnRequestReport;
        private System.Windows.Forms.Button btnHospitalReport;
        private System.Windows.Forms.Button btnBloodIssueReport;
        private System.Windows.Forms.Button btnDonationReport;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Label lblRecordCount;
        private System.Windows.Forms.Label lblTotalDonors;
        private System.Windows.Forms.Label lblTotalUnits;
        private System.Windows.Forms.Label lblTotalHospitals;
        private System.Windows.Forms.Label lblFulfilledRequests;
        private System.Windows.Forms.Label lblPendingRequests;
        private System.Windows.Forms.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.btnDonorReport = new System.Windows.Forms.Button();
            this.btnStockReport = new System.Windows.Forms.Button();
            this.btnRequestReport = new System.Windows.Forms.Button();
            this.btnHospitalReport = new System.Windows.Forms.Button();
            this.btnBloodIssueReport = new System.Windows.Forms.Button();
            this.btnDonationReport = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.lblRecordCount = new System.Windows.Forms.Label();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(217, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "REPORTS DASHBOARD";
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvReport.BackgroundColor = System.Drawing.Color.White;
            this.dgvReport.Location = new System.Drawing.Point(12, 230);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReport.Size = new System.Drawing.Size(960, 350);
            this.dgvReport.TabIndex = 1;
            // 
            // Summary Cards Panel
            // 
            System.Windows.Forms.Panel summaryPanel = new System.Windows.Forms.Panel();
            summaryPanel.Location = new System.Drawing.Point(12, 50);
            summaryPanel.Size = new System.Drawing.Size(960, 100);
            summaryPanel.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // Donor Summary Card
            System.Windows.Forms.GroupBox donorCard = new System.Windows.Forms.GroupBox();
            donorCard.Text = "Total Donors";
            donorCard.Location = new System.Drawing.Point(20, 15);
            donorCard.Size = new System.Drawing.Size(170, 70);
            this.lblTotalDonors = new System.Windows.Forms.Label();
            this.lblTotalDonors.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalDonors.ForeColor = System.Drawing.Color.Blue;
            this.lblTotalDonors.Location = new System.Drawing.Point(20, 35);
            this.lblTotalDonors.Size = new System.Drawing.Size(170, 30);
            this.lblTotalDonors.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            donorCard.Controls.Add(this.lblTotalDonors);

            // Blood Stock Card
            System.Windows.Forms.GroupBox stockCard = new System.Windows.Forms.GroupBox();
            stockCard.Text = "Blood Units Available";
            stockCard.Location = new System.Drawing.Point(210, 15);
            stockCard.Size = new System.Drawing.Size(170, 70);
            this.lblTotalUnits = new System.Windows.Forms.Label();
            this.lblTotalUnits.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalUnits.ForeColor = System.Drawing.Color.Green;
            this.lblTotalUnits.Location = new System.Drawing.Point(210, 35);
            this.lblTotalUnits.Size = new System.Drawing.Size(170, 30);
            this.lblTotalUnits.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            stockCard.Controls.Add(this.lblTotalUnits);

            // Hospitals Card
            System.Windows.Forms.GroupBox hospitalCard = new System.Windows.Forms.GroupBox();
            hospitalCard.Text = "Total Hospitals";
            hospitalCard.Location = new System.Drawing.Point(400, 15);
            hospitalCard.Size = new System.Drawing.Size(170, 70);
            this.lblTotalHospitals = new System.Windows.Forms.Label();
            this.lblTotalHospitals.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalHospitals.ForeColor = System.Drawing.Color.Orange;
            this.lblTotalHospitals.Location = new System.Drawing.Point(400, 35);
            this.lblTotalHospitals.Size = new System.Drawing.Size(170, 30);
            this.lblTotalHospitals.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            hospitalCard.Controls.Add(this.lblTotalHospitals);

            // Fulfilled Requests Card
            System.Windows.Forms.GroupBox fulfilledCard = new System.Windows.Forms.GroupBox();
            fulfilledCard.Text = "Requests Fulfilled";
            fulfilledCard.Location = new System.Drawing.Point(590, 15);
            fulfilledCard.Size = new System.Drawing.Size(170, 70);
            this.lblFulfilledRequests = new System.Windows.Forms.Label();
            this.lblFulfilledRequests.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblFulfilledRequests.ForeColor = System.Drawing.Color.Green;
            this.lblFulfilledRequests.Location = new System.Drawing.Point(590, 35);
            this.lblFulfilledRequests.Size = new System.Drawing.Size(170, 30);
            this.lblFulfilledRequests.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            fulfilledCard.Controls.Add(this.lblFulfilledRequests);

            // Pending Requests Card
            System.Windows.Forms.GroupBox pendingCard = new System.Windows.Forms.GroupBox();
            pendingCard.Text = "Pending Requests";
            pendingCard.Location = new System.Drawing.Point(780, 15);
            pendingCard.Size = new System.Drawing.Size(170, 70);
            this.lblPendingRequests = new System.Windows.Forms.Label();
            this.lblPendingRequests.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblPendingRequests.ForeColor = System.Drawing.Color.Red;
            this.lblPendingRequests.Location = new System.Drawing.Point(780, 35);
            this.lblPendingRequests.Size = new System.Drawing.Size(170, 30);
            this.lblPendingRequests.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            pendingCard.Controls.Add(this.lblPendingRequests);

            summaryPanel.Controls.Add(donorCard);
            summaryPanel.Controls.Add(stockCard);
            summaryPanel.Controls.Add(hospitalCard);
            summaryPanel.Controls.Add(fulfilledCard);
            summaryPanel.Controls.Add(pendingCard);
            // 
            // Report Buttons Panel
            // 
            System.Windows.Forms.Panel buttonPanel = new System.Windows.Forms.Panel();
            buttonPanel.Location = new System.Drawing.Point(12, 160);
            buttonPanel.Size = new System.Drawing.Size(960, 60);

            this.btnDonorReport = new System.Windows.Forms.Button();
            this.btnDonorReport.Text = "📋 Donor Report";
            this.btnDonorReport.Size = new System.Drawing.Size(130, 40);
            this.btnDonorReport.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnDonorReport.ForeColor = System.Drawing.Color.White;
            this.btnDonorReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDonorReport.Location = new System.Drawing.Point(10, 10);

            this.btnStockReport = new System.Windows.Forms.Button();
            this.btnStockReport.Text = "🩸 Stock Report";
            this.btnStockReport.Size = new System.Drawing.Size(130, 40);
            this.btnStockReport.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnStockReport.ForeColor = System.Drawing.Color.White;
            this.btnStockReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStockReport.Location = new System.Drawing.Point(150, 10);

            this.btnRequestReport = new System.Windows.Forms.Button();
            this.btnRequestReport.Text = "🏥 Request Report";
            this.btnRequestReport.Size = new System.Drawing.Size(130, 40);
            this.btnRequestReport.BackColor = System.Drawing.Color.FromArgb(241, 196, 15);
            this.btnRequestReport.ForeColor = System.Drawing.Color.White;
            this.btnRequestReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequestReport.Location = new System.Drawing.Point(290, 10);

            this.btnHospitalReport = new System.Windows.Forms.Button();
            this.btnHospitalReport.Text = "🏨 Hospital Report";
            this.btnHospitalReport.Size = new System.Drawing.Size(130, 40);
            this.btnHospitalReport.BackColor = System.Drawing.Color.FromArgb(155, 89, 182);
            this.btnHospitalReport.ForeColor = System.Drawing.Color.White;
            this.btnHospitalReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHospitalReport.Location = new System.Drawing.Point(430, 10);

            this.btnBloodIssueReport = new System.Windows.Forms.Button();
            this.btnBloodIssueReport.Text = "📦 Issue Report";
            this.btnBloodIssueReport.Size = new System.Drawing.Size(130, 40);
            this.btnBloodIssueReport.BackColor = System.Drawing.Color.FromArgb(230, 76, 60);
            this.btnBloodIssueReport.ForeColor = System.Drawing.Color.White;
            this.btnBloodIssueReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBloodIssueReport.Location = new System.Drawing.Point(570, 10);

            this.btnDonationReport = new System.Windows.Forms.Button();
            this.btnDonationReport.Text = "📊 Donation Summary";
            this.btnDonationReport.Size = new System.Drawing.Size(150, 40);
            this.btnDonationReport.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.btnDonationReport.ForeColor = System.Drawing.Color.White;
            this.btnDonationReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDonationReport.Location = new System.Drawing.Point(710, 10);

            buttonPanel.Controls.Add(this.btnDonorReport);
            buttonPanel.Controls.Add(this.btnStockReport);
            buttonPanel.Controls.Add(this.btnRequestReport);
            buttonPanel.Controls.Add(this.btnHospitalReport);
            buttonPanel.Controls.Add(this.btnBloodIssueReport);
            buttonPanel.Controls.Add(this.btnDonationReport);
            // 
            // Search Panel
            // 
            this.lblSearch = new System.Windows.Forms.Label();
            this.lblSearch.Text = "🔍 Search:";
            this.lblSearch.Location = new System.Drawing.Point(12, 200);
            this.lblSearch.Size = new System.Drawing.Size(60, 23);

            this.txtSearch = new System.Windows.Forms.TextBox();
            this.txtSearch.Location = new System.Drawing.Point(70, 197);
            this.txtSearch.Size = new System.Drawing.Size(250, 23);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.lblRecordCount = new System.Windows.Forms.Label();
            this.lblRecordCount.Location = new System.Drawing.Point(350, 200);
            this.lblRecordCount.Size = new System.Drawing.Size(300, 23);
            this.lblRecordCount.Text = "Total Records: 0";
            // 
            // Export/Print Buttons
            // 
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnExportExcel.Text = "📎 Export to Excel";
            this.btnExportExcel.Size = new System.Drawing.Size(130, 35);
            this.btnExportExcel.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnExportExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportExcel.Location = new System.Drawing.Point(700, 595);

            this.btnPrint = new System.Windows.Forms.Button();
            this.btnPrint.Text = "🖨️ Print Report";
            this.btnPrint.Size = new System.Drawing.Size(120, 35);
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Location = new System.Drawing.Point(840, 595);

            this.btnClose = new System.Windows.Forms.Button();
            this.btnClose.Text = "❌ Close";
            this.btnClose.Size = new System.Drawing.Size(100, 35);
            this.btnClose.BackColor = System.Drawing.Color.Gray;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(12, 595);
            // 
            // Print Dialog
            // 
            this.printPreviewDialog1.Document = this.printDocument1;
            this.printPreviewDialog1.UseAntiAlias = true;
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 642);
            this.Controls.Add(summaryPanel);
            this.Controls.Add(buttonPanel);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblRecordCount);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvReport);
            this.Controls.Add(this.btnExportExcel);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnClose);
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Blood Bank Reports";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

            // Attach event handlers
            this.btnDonorReport.Click += new System.EventHandler(this.btnDonorReport_Click);
            this.btnStockReport.Click += new System.EventHandler(this.btnStockReport_Click);
            this.btnRequestReport.Click += new System.EventHandler(this.btnRequestReport_Click);
            this.btnHospitalReport.Click += new System.EventHandler(this.btnHospitalReport_Click);
            this.btnBloodIssueReport.Click += new System.EventHandler(this.btnBloodIssueReport_Click);
            this.btnDonationReport.Click += new System.EventHandler(this.btnDonationReport_Click);
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
        }
    }
}