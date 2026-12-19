using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PurchaseManagementSystem
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter your username and password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = Db.CreateConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.tblUser WHERE Username = @username AND Password = @password", con))
                {
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                    con.Open();
                    int matches = Convert.ToInt32(cmd.ExecuteScalar());
                    if (matches == 1)
                    {
                        Hide();
                        using (FrmMain main = new FrmMain(txtUsername.Text.Trim())) main.ShowDialog();
                        txtPassword.Clear();
                        Show();
                    }
                    else MessageBox.Show("Incorrect username or password.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not connect or check tblUser. Confirm the connection string and table/column names.\n\n" + ex.Message,
                    "Database connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e) { Close(); }
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e) { txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked; }
    }
}
