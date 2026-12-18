using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PurchaseManagementSystem
{
    public partial class FrmLogin : Form
    {
        string connectionString =
    @"Data Source=LAPTOP-74DQCRB4\SQLEXPRESS;
      Initial Catalog=PurchaseManagementDB;
      Integrated Security=True;";
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" ||
                txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Please enter your username and password.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"
                SELECT Role
                FROM dbo.tblUser
                WHERE Username = @Username
                AND Password = @Password";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@Username", txtUsername.Text.Trim());

                    command.Parameters.AddWithValue(
                        "@Password", txtPassword.Text);

                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string userRole = result.ToString();

                        MessageBox.Show(
                            "Login successful!\nWelcome, " + userRole + "!");

                        Form1 dashboard = new Form1();

                        dashboard.UserRole = userRole;
                        dashboard.ApplyUserPermissions();

                        dashboard.Show();

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Login error: " + ex.Message);
                }
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Are you sure you want to exit?",
        "Exit Application",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

    }



}
