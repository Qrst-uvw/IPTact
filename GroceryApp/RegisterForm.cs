using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GroceryApp
{
    public partial class RegisterForm : Form
    {
        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnRegister;

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.lblUsername = new Label();
            this.lblPassword = new Label();
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnRegister = new Button();

            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(12, 9);
            this.lblUsername.Text = "Username";

            this.txtUsername.Location = new System.Drawing.Point(12, 27);
            this.txtUsername.Size = new System.Drawing.Size(260, 23);

            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(12, 60);
            this.lblPassword.Text = "Password";

            this.txtPassword.Location = new System.Drawing.Point(12, 78);
            this.txtPassword.Size = new System.Drawing.Size(260, 23);
            this.txtPassword.UseSystemPasswordChar = true;

            this.btnRegister.Location = new System.Drawing.Point(12, 110);
            this.btnRegister.Size = new System.Drawing.Size(260, 30);
            this.btnRegister.Text = "Register";
            this.btnRegister.Click += BtnRegister_Click;

            this.ClientSize = new System.Drawing.Size(284, 161);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnRegister);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Register";
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            var username = txtUsername.Text?.Trim();
            var password = txtPassword.Text ?? string.Empty;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            var cs = ConfigurationManager.ConnectionStrings["GroceryDBConnection"];
            if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
            {
                MessageBox.Show("Missing GroceryDBConnection in config.");
                return;
            }

            try
            {
                using (var conn = new SqlConnection(cs.ConnectionString))
                {
                    conn.Open();
                    var createCmd = new SqlCommand(@"IF OBJECT_ID('dbo.UsersT','U') IS NULL
BEGIN
    CREATE TABLE dbo.UsersT(
        Id INT IDENTITY PRIMARY KEY,
        Username NVARCHAR(200) NOT NULL UNIQUE,
        Password NVARCHAR(256) NULL
    )
END", conn);
                    createCmd.ExecuteNonQuery();

                    var checkCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.UsersT WHERE Username = @u", conn);
                    checkCmd.Parameters.AddWithValue("@u", username);
                    var exists = (int)checkCmd.ExecuteScalar() > 0;
                    if (exists)
                    {
                        MessageBox.Show("Username already exists.");
                        return;
                    }

                    var insertCmd = new SqlCommand("INSERT INTO dbo.UsersT (Username, Password) VALUES (@u,@p)", conn);
                    insertCmd.Parameters.AddWithValue("@u", username);
                    insertCmd.Parameters.AddWithValue("@p", password);
                    insertCmd.ExecuteNonQuery();

                    MessageBox.Show("Registered successfully.");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
