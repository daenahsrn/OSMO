using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace OfficeSupplyRequestSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            DatabaseHelper.InitializeDatabase();   // create tables + seed data on first run
        }

        // ── Login button click ───────────────────────────────────────────────
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "SELECT UserID, Role FROM Users WHERE Username = @u AND Password = @p";
            MySqlParameter[] prms = {
                new MySqlParameter("@u", username),
                new MySqlParameter("@p", password)
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, prms);

            if (dt.Rows.Count == 1)
            {
                int    userID = Convert.ToInt32(dt.Rows[0]["UserID"]);
                string role   = dt.Rows[0]["Role"].ToString();

                this.Hide();

                if (role == "Admin")
                {
                    AdminModule adminForm = new AdminModule(userID, username);
                    adminForm.FormClosed += (s, args) => this.Close();
                    adminForm.Show();
                }
                else
                {
                    UserModule userForm = new UserModule(userID, username);
                    userForm.FormClosed += (s, args) => this.Close();
                    userForm.Show();
                }
            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.",
                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        // Allow pressing Enter on password field to trigger login
        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnLogin_Click(sender, e);
        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtPassword.Focus();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
