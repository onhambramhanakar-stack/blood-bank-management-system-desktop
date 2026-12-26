using System;
using System.Windows.Forms;
using BloodBankManagementSystem.DataAccess;

namespace BloodBankManagementSystem.Forms
{
    public partial class LoginForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            string query = "SELECT COUNT(*) FROM Users WHERE Username = @User AND PasswordHash = @Pass AND IsActive = 1";
            SqlParameter[] parameters = {
                new SqlParameter("@User", username),
                new SqlParameter("@Pass", password)
            };

            int count = Convert.ToInt32(db.ExecuteScalar(query, parameters));

            if (count > 0)
            {
                MessageBox.Show("Login successful!");
                DashboardForm dashboard = new DashboardForm(username);
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password!");
            }
        }
    }
}