using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using BloodBankManagementSystem.DataAccess;

namespace BloodBankManagementSystem.Forms
{
    public partial class BloodIssueForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();

        public BloodIssueForm()
        {
            InitializeComponent();
            LoadPendingRequests();
        }

        private void LoadPendingRequests()
        {
            try
            {
                string query = @"SELECT r.RequestID, r.PatientName, r.BloodGroup, r.UnitsRequired,
                                        h.HospitalName, r.RequestDate, r.Status
                                 FROM PatientRequests r
                                 JOIN Hospitals h ON r.HospitalID = h.HospitalID
                                 WHERE r.Status = 'Pending'
                                 ORDER BY r.RequestDate DESC";

                DataTable dt = db.ExecuteQuery(query);
                dgvPendingRequests.DataSource = dt;

                // Set column headers
                if (dgvPendingRequests.Columns.Count > 0)
                {
                    dgvPendingRequests.Columns["RequestID"].HeaderText = "Request ID";
                    dgvPendingRequests.Columns["PatientName"].HeaderText = "Patient Name";
                    dgvPendingRequests.Columns["BloodGroup"].HeaderText = "Blood Group";
                    dgvPendingRequests.Columns["UnitsRequired"].HeaderText = "Units Required";
                    dgvPendingRequests.Columns["HospitalName"].HeaderText = "Hospital";
                    dgvPendingRequests.Columns["RequestDate"].HeaderText = "Request Date";
                    dgvPendingRequests.Columns["Status"].HeaderText = "Status";

                    // Hide Status column since all are Pending
                    dgvPendingRequests.Columns["Status"].Visible = false;
                }

                lblRequestCount.Text = $"Total Pending Requests: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading requests: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (dgvPendingRequests.CurrentRow == null)
            {
                MessageBox.Show("Please select a request first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get selected request details
            int requestID = Convert.ToInt32(dgvPendingRequests.CurrentRow.Cells["RequestID"].Value);
            string patientName = dgvPendingRequests.CurrentRow.Cells["PatientName"].Value.ToString();
            string bloodGroup = dgvPendingRequests.CurrentRow.Cells["BloodGroup"].Value.ToString();
            int requiredUnits = Convert.ToInt32(dgvPendingRequests.CurrentRow.Cells["UnitsRequired"].Value);
            string hospitalName = dgvPendingRequests.CurrentRow.Cells["HospitalName"].Value.ToString();

            // Confirm before issuing
            DialogResult confirm = MessageBox.Show(
                $"Issue {requiredUnits} unit(s) of {bloodGroup} blood to:\n\n" +
                $"Patient: {patientName}\n" +
                $"Hospital: {hospitalName}\n\n" +
                $"Are you sure?",
                "Confirm Blood Issue",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                // Check available stock first
                string stockQuery = "SELECT UnitsAvailable FROM BloodStock WHERE BloodGroup = @BloodGroup";
                SqlParameter[] stockParams = { new SqlParameter("@BloodGroup", bloodGroup) };
                object stockResult = db.ExecuteScalar(stockQuery, stockParams);

                int availableUnits = stockResult != null ? Convert.ToInt32(stockResult) : 0;

                if (availableUnits < requiredUnits)
                {
                    MessageBox.Show(
                        $"Insufficient blood stock!\n\n" +
                        $"Required: {requiredUnits} units\n" +
                        $"Available: {availableUnits} units\n\n" +
                        $"Please wait for more donations.",
                        "Stock Insufficient",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Begin transaction - ensures data consistency
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Update blood stock (reduce units)
                            string updateStock = @"UPDATE BloodStock 
                                                   SET UnitsAvailable = UnitsAvailable - @Units,
                                                       LastUpdated = GETDATE() 
                                                   WHERE BloodGroup = @BloodGroup";

                            using (SqlCommand cmd1 = new SqlCommand(updateStock, conn, transaction))
                            {
                                cmd1.Parameters.AddWithValue("@Units", requiredUnits);
                                cmd1.Parameters.AddWithValue("@BloodGroup", bloodGroup);
                                cmd1.ExecuteNonQuery();
                            }

                            // 2. Update patient request status to 'Fulfilled'
                            string updateRequest = "UPDATE PatientRequests SET Status = 'Fulfilled' WHERE RequestID = @RequestID";

                            using (SqlCommand cmd2 = new SqlCommand(updateRequest, conn, transaction))
                            {
                                cmd2.Parameters.AddWithValue("@RequestID", requestID);
                                cmd2.ExecuteNonQuery();
                            }

                            // 3. Record the blood issue
                            string insertIssue = @"INSERT INTO BloodIssues (RequestID, BloodGroup, UnitsIssued, IssuedToHospitalID, IssueDate)
                                                   SELECT @RequestID, @BloodGroup, @Units, HospitalID, GETDATE()
                                                   FROM PatientRequests WHERE RequestID = @RequestID";

                            using (SqlCommand cmd3 = new SqlCommand(insertIssue, conn, transaction))
                            {
                                cmd3.Parameters.AddWithValue("@RequestID", requestID);
                                cmd3.Parameters.AddWithValue("@BloodGroup", bloodGroup);
                                cmd3.Parameters.AddWithValue("@Units", requiredUnits);
                                cmd3.ExecuteNonQuery();
                            }

                            // Commit transaction
                            transaction.Commit();

                            MessageBox.Show(
                                $"✓ Blood issued successfully!\n\n" +
                                $"Patient: {patientName}\n" +
                                $"Blood Group: {bloodGroup}\n" +
                                $"Units Issued: {requiredUnits}\n" +
                                $"Hospital: {hospitalName}",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            // Refresh the pending requests list
                            LoadPendingRequests();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show("Error during blood issue: " + ex.Message, "Transaction Failed",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPendingRequests();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // Search/filter functionality
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadPendingRequests();
            }
            else
            {
                try
                {
                    string query = @"SELECT r.RequestID, r.PatientName, r.BloodGroup, r.UnitsRequired,
                                            h.HospitalName, r.RequestDate, r.Status
                                     FROM PatientRequests r
                                     JOIN Hospitals h ON r.HospitalID = h.HospitalID
                                     WHERE r.Status = 'Pending' 
                                     AND (r.PatientName LIKE @Search 
                                          OR r.BloodGroup LIKE @Search
                                          OR h.HospitalName LIKE @Search)
                                     ORDER BY r.RequestDate DESC";

                    SqlParameter[] parameters = {
                        new SqlParameter("@Search", "%" + searchText + "%")
                    };

                    DataTable dt = db.ExecuteQuery(query, parameters);
                    dgvPendingRequests.DataSource = dt;
                    lblRequestCount.Text = $"Total Pending Requests: {dt.Rows.Count}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching: " + ex.Message);
                }
            }
        }

        private void dgvPendingRequests_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Double-click to issue blood (same as clicking Issue button)
            if (e.RowIndex >= 0)
            {
                btnIssue_Click(sender, e);
            }
        }
    }
}