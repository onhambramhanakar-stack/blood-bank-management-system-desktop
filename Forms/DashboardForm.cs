using System;
using System.Data;
using System.Windows.Forms;
using BloodBankManagementSystem.DataAccess;

namespace BloodBankManagementSystem.Forms
{
    public partial class DashboardForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private string loggedInUser;

        public DashboardForm(string username)
        {
            InitializeComponent();
            loggedInUser = username;
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            // Total Donors
            string donorQuery = "SELECT COUNT(*) FROM Donors";
            lblTotalDonors.Text = db.ExecuteScalar(donorQuery).ToString();

            // Total Blood Units Available
            string bloodQuery = "SELECT SUM(UnitsAvailable) FROM BloodStock";
            lblTotalUnits.Text = db.ExecuteScalar(bloodQuery).ToString();

            // Pending Requests
            string requestQuery = "SELECT COUNT(*) FROM PatientRequests WHERE Status = 'Pending'";
            lblPendingRequests.Text = db.ExecuteScalar(requestQuery).ToString();

            // Total Hospitals
            string hospitalQuery = "SELECT COUNT(*) FROM Hospitals";
            lblTotalHospitals.Text = db.ExecuteScalar(hospitalQuery).ToString();

            // Load Blood Stock Summary
            LoadBloodStockGrid();
        }

        private void LoadBloodStockGrid()
        {
            string query = "SELECT BloodGroup, UnitsAvailable FROM BloodStock ORDER BY BloodGroup";
            DataTable dt = db.ExecuteQuery(query);
            dgvBloodStock.DataSource = dt;
        }

        // Navigation Buttons
        private void btnDonors_Click(object sender, EventArgs e)
        {
            DonorForm donorForm = new DonorForm();
            donorForm.ShowDialog();
            LoadDashboardData();
        }

        private void btnHospitals_Click(object sender, EventArgs e)
        {
            HospitalForm hospitalForm = new HospitalForm();
            hospitalForm.ShowDialog();
            LoadDashboardData();
        }

        private void btnRequests_Click(object sender, EventArgs e)
        {
            PatientRequestForm requestForm = new PatientRequestForm();
            requestForm.ShowDialog();
            LoadDashboardData();
        }

        private void btnBloodIssue_Click(object sender, EventArgs e)
        {
            BloodIssueForm issueForm = new BloodIssueForm();
            issueForm.ShowDialog();
            LoadDashboardData();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportsForm reportsForm = new ReportsForm();
            reportsForm.ShowDialog();
        }
    }
}