using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GroceryApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Initialize DB connection check optional
            try
            {
                var cs = ConfigurationManager.ConnectionStrings["GroceryDBConnection"];
                if (cs != null && !string.IsNullOrWhiteSpace(cs.ConnectionString))
                {
                    using (var conn = new SqlConnection(cs.ConnectionString))
                    {
                        conn.Open();
                        // silent connect
                    }
                }
            }
            catch
            {
                // ignore startup DB errors
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (var rf = new RegisterForm())
            {
                rf.ShowDialog(this);
            }
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            // very simple validation - any non-empty username/password will open the grocery list
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter username and password.", "Missing credentials", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cs = ConfigurationManager.ConnectionStrings["GroceryDBConnection"];
            if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
            {
                MessageBox.Show("Missing GroceryDBConnection in config.", "Configuration error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var conn = new SqlConnection(cs.ConnectionString))
                {
                    conn.Open();

                    // ensure UsersT exists
                    var createCmd = new SqlCommand(@"IF OBJECT_ID('dbo.UsersT','U') IS NULL
BEGIN
    CREATE TABLE dbo.UsersT(
        UserId INT IDENTITY PRIMARY KEY,
        CategoryId INT NULL,
        FirstName NVARCHAR(200) NULL,
        LastName NVARCHAR(200) NULL,
        Address NVARCHAR(500) NULL,
        Username NVARCHAR(200) NOT NULL UNIQUE,
        Password NVARCHAR(256) NULL
    )
END", conn);
                    createCmd.ExecuteNonQuery();

                    // check credentials
                    var checkCmd = new SqlCommand("SELECT Password FROM dbo.UsersT WHERE Username = @u", conn);
                    checkCmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                    var obj = checkCmd.ExecuteScalar();
                    if (obj == null)
                    {
                        MessageBox.Show("No users found!", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    var storedPassword = (obj == DBNull.Value) ? null : (string)obj;
                    if (!string.Equals(storedPassword ?? string.Empty, txtPassword.Text, StringComparison.Ordinal))
                    {
                        MessageBox.Show("Incorrect Password", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var listForm = new Form2();
                    listForm.FormClosed += (s, args) => this.Show();
                    listForm.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to database: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // clear fields
            txtUsername.Clear();
            txtPassword.Clear();
        }

        private void linkForgot_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Password reset is not implemented in this sample.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
