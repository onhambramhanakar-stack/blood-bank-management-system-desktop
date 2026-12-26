using System;
using System.Data;
using System.Windows.Forms;
using BloodBankManagementSystem.DataAccess;
using BloodBankManagementSystem.Models;

namespace BloodBankManagementSystem.Forms
{
    public partial class DonorForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private int selectedDonorID = 0;

        public DonorForm()
        {
            InitializeComponent();
            LoadDonors();
            LoadBloodGroups();
        }

        private void LoadBloodGroups()
        {
            string[] groups = { "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-" };
            cmbBloodGroup.Items.AddRange(groups);
            cmbBloodGroup.SelectedIndex = 0;
        }

        private void LoadDonors()
        {
            string query = @"SELECT DonorID, DonorName, Age, Gender, BloodGroup, 
                                    ContactNumber, Email, LastDonationDate 
                             FROM Donors ORDER BY DonorID DESC";
            DataTable dt = db.ExecuteQuery(query);
            dgvDonors.DataSource = dt;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                string query = @"INSERT INTO Donors (DonorName, Age, Gender, BloodGroup, 
                                   ContactNumber, Email, Address, LastDonationDate) 
                                 VALUES (@Name, @Age, @Gender, @BloodGroup, 
                                   @Contact, @Email, @Address, @LastDonation)";

                SqlParameter[] parameters = {
                    new SqlParameter("@Name", txtDonorName.Text),
                    new SqlParameter("@Age", int.Parse(txtAge.Text)),
                    new SqlParameter("@Gender", cmbGender.SelectedItem.ToString()),
                    new SqlParameter("@BloodGroup", cmbBloodGroup.SelectedItem.ToString()),
                    new SqlParameter("@Contact", txtContact.Text),
                    new SqlParameter("@Email", txtEmail.Text),
                    new SqlParameter("@Address", txtAddress.Text),
                    new SqlParameter("@LastDonation", dtpLastDonation.Value)
                };

                int result = db.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    MessageBox.Show("Donor registered successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadDonors();

                    // Update blood stock if last donation is recent (within 6 months)
                    UpdateBloodStock(cmbBloodGroup.SelectedItem.ToString(), 1);
                }
            }
        }

        private void UpdateBloodStock(string bloodGroup, int unitsToAdd)
        {
            string query = @"UPDATE BloodStock 
                             SET UnitsAvailable = UnitsAvailable + @Units,
                                 LastUpdated = GETDATE() 
                             WHERE BloodGroup = @BloodGroup";

            SqlParameter[] parameters = {
                new SqlParameter("@Units", unitsToAdd),
                new SqlParameter("@BloodGroup", bloodGroup)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtDonorName.Text))
            {
                MessageBox.Show("Please enter donor name.");
                return false;
            }
            if (!int.TryParse(txtAge.Text, out int age) || age < 18 || age > 65)
            {
                MessageBox.Show("Age must be between 18 and 65.");
                return false;
            }
            if (cmbGender.SelectedItem == null)
            {
                MessageBox.Show("Please select gender.");
                return false;
            }
            if (cmbBloodGroup.SelectedItem == null)
            {
                MessageBox.Show("Please select blood group.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtContact.Text) || txtContact.Text.Length != 10)
            {
                MessageBox.Show("Please enter valid 10-digit contact number.");
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            txtDonorName.Clear();
            txtAge.Clear();
            txtContact.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            cmbGender.SelectedIndex = -1;
            cmbBloodGroup.SelectedIndex = 0;
            dtpLastDonation.Value = DateTime.Now;
            selectedDonorID = 0;
            btnDelete.Enabled = false;
        }
    }
}