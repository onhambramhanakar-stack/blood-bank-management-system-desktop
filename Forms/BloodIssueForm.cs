using System;
using System.Data;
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
            LoadBloodGroups();
        }

        private void LoadPendingRequests()
        {
            string query = @"SELECT r.RequestID, r.PatientName, r.BloodGroup, r.UnitsRequired,
                                    h.HospitalName, r.RequestDate
                             FROM PatientRequests r
                             JOIN Hospitals h ON r.HospitalID = h.HospitalID
                             WHERE r.Status = 'Pending'";
            DataTable dt = db.ExecuteQuery(query);
            dgvPendingRequests.DataSource = dt;
        }

        private void LoadBloodGroups()
        {
            string[] groups = { "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-" };
            cmbBloodGroup.Items.AddRange(groups);
        }

        private void btnCheckAvailability_Click(object sender, EventArgs e)
        {
            if (cmbBloodGroup.SelectedItem == null)
            {
                MessageBox.Show("Select blood group first.");
                return;
            }

            string bloodGroup = cmbBloodGroup.SelectedItem.ToString();
            string query = "SELECT UnitsAvailable FROM BloodStock WHERE BloodGroup = @BloodGroup";
            SqlParameter[] parameters = { new SqlParameter("@BloodGroup", bloodGroup) };

            object result = db.ExecuteScalar(query, parameters);
            int availableUnits = result != null ? Convert.ToInt32(result) : 0;

            lblAvailableUnits.Text = $"Available: {availableUnits} units";

            if (availableUnits > 0)
                btnIssue.Enabled = true;
            else
                btnIssue.Enabled = false;
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (dgvPendingRequests.CurrentRow == null)
            {
                MessageBox.Show("Select a pending request first.");
                return;
            }

            int requestID = Convert.ToInt32(dgvPendingRequests.CurrentRow.Cells["RequestID"].Value);
            string bloodGroup = dgvPendingRequests.CurrentRow.Cells["BloodGroup"].Value.ToString();
            int requiredUnits = Convert.ToInt32(dgvPendingRequests.CurrentRow.Cells["UnitsRequired"].Value);

            // Check stock again
            string stockQuery = "SELECT UnitsAvailable FROM BloodStock WHERE BloodGroup = @BloodGroup";
            SqlParameter[] stockParams = { new SqlParameter("@BloodGroup", bloodGroup) };
            int available = Convert.ToInt32(db.ExecuteScalar(stockQuery, stockParams));

            if (available >= requiredUnits)
            {
                // Begin transaction
                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Update blood stock
                            string updateStock = @"UPDATE BloodStock 
                                                   SET UnitsAvailable = UnitsAvailable - @Units,
                                                       LastUpdated = GETDATE() 
                                                   WHERE BloodGroup = @BloodGroup";
                            using (var cmd = new SqlCommand(updateStock, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Units", requiredUnits);
                                cmd.Parameters.AddWithValue("@BloodGroup", bloodGroup);
                                cmd.ExecuteNonQuery();
                            }

                            // Update request status
                            string updateRequest = "UPDATE PatientRequests SET Status = 'Fulfilled' WHERE RequestID = @RequestID";
                            using (var cmd = new SqlCommand(updateRequest, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@RequestID", requestID);
                                cmd.ExecuteNonQuery();
                            }

                            // Record blood issue
                            string insertIssue = @"INSERT INTO BloodIssues (RequestID, BloodGroup, UnitsIssued, IssuedToHospitalID)
                                                   SELECT @RequestID, @BloodGroup, @Units, HospitalID 
                                                   FROM PatientRequests WHERE RequestID = @RequestID";
                            using (var cmd = new SqlCommand(insertIssue, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@RequestID", requestID);
                                cmd.Parameters.AddWithValue("@BloodGroup", bloodGroup);
                                cmd.Parameters.AddWithValue("@Units", requiredUnits);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            MessageBox.Show($"Issued {requiredUnits} units of {bloodGroup} blood successfully!",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LoadPendingRequests();
                            btnCheckAvailability.PerformClick();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show("Error: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show($"Insufficient stock! Only {available} units available.",
                    "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}