using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BloodBankManagementSystem.DataAccess;

namespace BloodBankManagementSystem.Forms
{
    public partial class ReportsForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();

        public ReportsForm()
        {
            InitializeComponent();
            LoadSummaryCards();
        }

        private void LoadSummaryCards()
        {
            try
            {
                // Total Donors
                string donorQuery = "SELECT COUNT(*) FROM Donors";
                lblTotalDonors.Text = db.ExecuteScalar(donorQuery).ToString();

                // Total Blood Units Available
                string bloodQuery = "SELECT SUM(UnitsAvailable) FROM BloodStock";
                object bloodResult = db.ExecuteScalar(bloodQuery);
                lblTotalUnits.Text = (bloodResult == DBNull.Value ? "0" : bloodResult.ToString());

                // Total Hospitals
                string hospitalQuery = "SELECT COUNT(*) FROM Hospitals";
                lblTotalHospitals.Text = db.ExecuteScalar(hospitalQuery).ToString();

                // Total Requests Fulfilled
                string fulfilledQuery = "SELECT COUNT(*) FROM PatientRequests WHERE Status = 'Fulfilled'";
                lblFulfilledRequests.Text = db.ExecuteScalar(fulfilledQuery).ToString();

                // Total Pending Requests
                string pendingQuery = "SELECT COUNT(*) FROM PatientRequests WHERE Status = 'Pending'";
                lblPendingRequests.Text = db.ExecuteScalar(pendingQuery).ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading summary: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDonorReport_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"SELECT DonorID, DonorName, Age, Gender, BloodGroup, 
                                        ContactNumber, Email, LastDonationDate, RegistrationDate
                                 FROM Donors 
                                 ORDER BY RegistrationDate DESC";

                DataTable dt = db.ExecuteQuery(query);
                dgvReport.DataSource = dt;
                lblTitle.Text = "📋 DONOR REPORT";
                lblRecordCount.Text = $"Total Donors: {dt.Rows.Count}";

                FormatDataGridView();
                HideColumns("DonorID");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading donor report: " + ex.Message);
            }
        }

        private void btnStockReport_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"SELECT BloodGroup, UnitsAvailable, LastUpdated 
                                 FROM BloodStock 
                                 ORDER BY BloodGroup";

                DataTable dt = db.ExecuteQuery(query);
                dgvReport.DataSource = dt;
                lblTitle.Text = "🩸 BLOOD STOCK REPORT";
                lblRecordCount.Text = $"Total Blood Groups: {dt.Rows.Count} | Total Units: {CalculateTotalUnits(dt)}";

                FormatDataGridView();
                ColorCodeStockRows();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading stock report: " + ex.Message);
            }
        }

        private void btnRequestReport_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"SELECT r.RequestID, r.PatientName, r.Age, r.BloodGroup, 
                                        r.UnitsRequired, h.HospitalName, r.RequestDate, r.Status
                                 FROM PatientRequests r
                                 JOIN Hospitals h ON r.HospitalID = h.HospitalID
                                 ORDER BY r.RequestDate DESC";

                DataTable dt = db.ExecuteQuery(query);
                dgvReport.DataSource = dt;
                lblTitle.Text = "🏥 PATIENT REQUESTS REPORT";

                int pending = 0, fulfilled = 0, cancelled = 0;
                foreach (DataRow row in dt.Rows)
                {
                    string status = row["Status"].ToString();
                    if (status == "Pending") pending++;
                    else if (status == "Fulfilled") fulfilled++;
                    else if (status == "Cancelled") cancelled++;
                }
                lblRecordCount.Text = $"Total: {dt.Rows.Count} | Pending: {pending} | Fulfilled: {fulfilled} | Cancelled: {cancelled}";

                FormatDataGridView();
                HideColumns("RequestID");
                ColorCodeStatusRows();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading request report: " + ex.Message);
            }
        }

        private void btnHospitalReport_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"SELECT h.HospitalID, h.HospitalName, h.Address, 
                                        h.ContactNumber, h.Email, h.RegistrationDate,
                                        COUNT(r.RequestID) as TotalRequests,
                                        SUM(CASE WHEN r.Status = 'Fulfilled' THEN r.UnitsRequired ELSE 0 END) as TotalUnitsReceived
                                 FROM Hospitals h
                                 LEFT JOIN PatientRequests r ON h.HospitalID = r.HospitalID
                                 GROUP BY h.HospitalID, h.HospitalName, h.Address, h.ContactNumber, h.Email, h.RegistrationDate
                                 ORDER BY TotalRequests DESC";

                DataTable dt = db.ExecuteQuery(query);
                dgvReport.DataSource = dt;
                lblTitle.Text = "🏨 HOSPITAL REPORT";
                lblRecordCount.Text = $"Total Hospitals: {dt.Rows.Count}";

                FormatDataGridView();
                HideColumns("HospitalID");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading hospital report: " + ex.Message);
            }
        }

        private void btnBloodIssueReport_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"SELECT i.IssueID, i.BloodGroup, i.UnitsIssued, i.IssueDate,
                                        r.PatientName, h.HospitalName, d.DonorName
                                 FROM BloodIssues i
                                 JOIN PatientRequests r ON i.RequestID = r.RequestID
                                 JOIN Hospitals h ON i.IssuedToHospitalID = h.HospitalID
                                 LEFT JOIN Donors d ON r.RequestID = d.DonorID
                                 ORDER BY i.IssueDate DESC";

                DataTable dt = db.ExecuteQuery(query);
                dgvReport.DataSource = dt;
                lblTitle.Text = "📦 BLOOD ISSUE REPORT";

                int totalUnits = 0;
                foreach (DataRow row in dt.Rows)
                {
                    totalUnits += Convert.ToInt32(row["UnitsIssued"]);
                }
                lblRecordCount.Text = $"Total Issues: {dt.Rows.Count} | Total Units Issued: {totalUnits}";

                FormatDataGridView();
                HideColumns("IssueID");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading blood issue report: " + ex.Message);
            }
        }

        private void btnDonationReport_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"SELECT BloodGroup, COUNT(*) as DonorCount, 
                                        SUM(CASE WHEN LastDonationDate >= DATEADD(month, -6, GETDATE()) THEN 1 ELSE 0 END) as ActiveDonors
                                 FROM Donors
                                 GROUP BY BloodGroup
                                 ORDER BY BloodGroup";

                DataTable dt = db.ExecuteQuery(query);
                dgvReport.DataSource = dt;
                lblTitle.Text = "📊 DONATION SUMMARY REPORT";
                lblRecordCount.Text = $"Total Blood Groups: {dt.Rows.Count}";

                FormatDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading donation report: " + ex.Message);
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("No data to export. Please load a report first.", "No Data",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV File|*.csv|Excel File|*.xls";
                saveFileDialog.Title = "Export Report";
                saveFileDialog.FileName = $"{lblTitle.Text.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportDataGridViewToCSV(dgvReport, saveFileDialog.FileName);
                    MessageBox.Show($"Report exported successfully!\n\nLocation: {saveFileDialog.FileName}",
                        "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting report: " + ex.Message, "Export Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("No data to print. Please load a report first.", "No Data",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font titleFont = new Font("Arial", 18, FontStyle.Bold);
            Font headerFont = new Font("Arial", 12, FontStyle.Bold);
            Font contentFont = new Font("Arial", 10, FontStyle.Regular);

            int y = 50;

            // Print Title
            e.Graphics.DrawString(lblTitle.Text, titleFont, Brushes.Black, 50, y);
            y += 40;

            // Print Date
            e.Graphics.DrawString($"Generated on: {DateTime.Now:dd/MM/yyyy HH:mm:ss}", contentFont, Brushes.Black, 50, y);
            y += 30;

            // Print Record Count
            e.Graphics.DrawString(lblRecordCount.Text, contentFont, Brushes.Black, 50, y);
            y += 40;

            // Print Column Headers
            for (int i = 0; i < dgvReport.Columns.Count; i++)
            {
                e.Graphics.DrawString(dgvReport.Columns[i].HeaderText, headerFont, Brushes.Black, 50 + (i * 120), y);
            }
            y += 30;

            // Print Data Rows
            for (int row = 0; row < Math.Min(dgvReport.Rows.Count, 30); row++)
            {
                for (int col = 0; col < dgvReport.Columns.Count; col++)
                {
                    string cellValue = dgvReport.Rows[row].Cells[col].Value?.ToString() ?? "";
                    e.Graphics.DrawString(cellValue, contentFont, Brushes.Black, 50 + (col * 120), y + (row * 25));
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                // Reload the last report
                if (lblTitle.Text.Contains("DONOR REPORT"))
                    btnDonorReport_Click(sender, e);
                else if (lblTitle.Text.Contains("STOCK REPORT"))
                    btnStockReport_Click(sender, e);
                else if (lblTitle.Text.Contains("REQUEST REPORT"))
                    btnRequestReport_Click(sender, e);
                else if (lblTitle.Text.Contains("HOSPITAL REPORT"))
                    btnHospitalReport_Click(sender, e);
                return;
            }

            if (dgvReport.DataSource is DataTable dt)
            {
                dt.DefaultView.RowFilter = string.Join(" OR ",
                    Array.ConvertAll(dgvReport.Columns.Cells,
                    col => $"[{col.HeaderText}] LIKE '%{searchText}%'"));
                lblRecordCount.Text = $"Filtered: {dt.DefaultView.Count} records";
            }
        }

        private void FormatDataGridView()
        {
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.AllowUserToAddRows = false;
            dgvReport.ReadOnly = true;
        }

        private void HideColumns(params string[] columnNames)
        {
            foreach (string colName in columnNames)
            {
                if (dgvReport.Columns.Contains(colName))
                    dgvReport.Columns[colName].Visible = false;
            }
        }

        private void ColorCodeStockRows()
        {
            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                int units = Convert.ToInt32(row.Cells["UnitsAvailable"].Value);

                if (units == 0)
                    row.DefaultCellStyle.BackColor = Color.LightCoral;  // Red - Out of stock
                else if (units <= 5)
                    row.DefaultCellStyle.BackColor = Color.LightYellow; // Yellow - Low stock
                else
                    row.DefaultCellStyle.BackColor = Color.LightGreen;  // Green - Good stock
            }
        }

        private void ColorCodeStatusRows()
        {
            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                string status = row.Cells["Status"].Value?.ToString();

                if (status == "Pending")
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                else if (status == "Fulfilled")
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                else if (status == "Cancelled")
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
            }
        }

        private int CalculateTotalUnits(DataTable dt)
        {
            int total = 0;
            foreach (DataRow row in dt.Rows)
            {
                total += Convert.ToInt32(row["UnitsAvailable"]);
            }
            return total;
        }

        private void ExportDataGridViewToCSV(DataGridView dgv, string filePath)
        {
            using (System.IO.StreamWriter sw = new System.IO.StreamWriter(filePath))
            {
                // Write headers
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    sw.Write(dgv.Columns[i].HeaderText);
                    if (i < dgv.Columns.Count - 1) sw.Write(",");
                }
                sw.WriteLine();

                // Write rows
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        string value = row.Cells[i].Value?.ToString() ?? "";
                        // Handle commas in values
                        if (value.Contains(","))
                            value = $"\"{value}\"";
                        sw.Write(value);
                        if (i < dgv.Columns.Count - 1) sw.Write(",");
                    }
                    sw.WriteLine();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}