using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace OfficeSupplyRequestSystem
{
    public partial class AdminModule : Form
    {
        private int    _adminID;
        private string _adminName;
        private int    _selectedRequestID = -1;

        public AdminModule(int adminID, string adminName)
        {
            InitializeComponent();
            _adminID   = adminID;
            _adminName = adminName;
            lblWelcome.Text = $"Welcome, {adminName}  |  Role: Administrator";
            LoadRequests();
        }

        // ── Load all requests ─────────────────────────────────────────────────
        private void LoadRequests()
        {
            string query = @"
                SELECT r.RequestID,
                       u.Username,
                       i.ItemName,
                       i.Quantity,
                       r.Status
                FROM   Requests r
                JOIN   Users    u ON r.UserID = u.UserID
                JOIN   Items    i ON r.ItemID  = i.ItemID
                ORDER  BY r.RequestID DESC";

            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            dgvRequests.DataSource = dt;

            if (dgvRequests.Columns.Count > 0)
            {
                dgvRequests.Columns["RequestID"].HeaderText = "Req #";
                dgvRequests.Columns["RequestID"].Width      = 60;
                dgvRequests.Columns["Username"].HeaderText  = "Username";
                dgvRequests.Columns["Username"].Width       = 140;
                dgvRequests.Columns["ItemName"].HeaderText  = "Item Name";
                dgvRequests.Columns["ItemName"].Width       = 200;
                dgvRequests.Columns["Quantity"].HeaderText  = "Qty";
                dgvRequests.Columns["Quantity"].Width       = 60;
                dgvRequests.Columns["Status"].HeaderText    = "Status";
                dgvRequests.Columns["Status"].AutoSizeMode  =
                    DataGridViewAutoSizeColumnMode.Fill;
            }

            ColorStatusRows();
            _selectedRequestID = -1;
            lblSelected.Text   = "No request selected.";
        }

        // Color-code rows by status
        private void ColorStatusRows()
        {
            foreach (DataGridViewRow row in dgvRequests.Rows)
            {
                if (row.Cells["Status"].Value == null) continue;
                string status = row.Cells["Status"].Value.ToString();
                switch (status)
                {
                    case "Pending":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 250, 205);
                        row.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(120, 90, 0);
                        break;
                    case "Approved":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(200, 240, 210);
                        row.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(0, 100, 40);
                        break;
                    case "Rejected":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 210, 210);
                        row.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(140, 0, 0);
                        break;
                }
            }
        }

        // ── Approve ───────────────────────────────────────────────────────────
        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (_selectedRequestID < 0) { AlertNoSelection(); return; }
            UpdateStatus("Approved");
        }

        // ── Reject ────────────────────────────────────────────────────────────
        private void btnReject_Click(object sender, EventArgs e)
        {
            if (_selectedRequestID < 0) { AlertNoSelection(); return; }
            UpdateStatus("Rejected");
        }

        private void UpdateStatus(string newStatus)
        {
            string query = "UPDATE Requests SET Status=@s WHERE RequestID=@id";
            MySqlParameter[] prms = {
                new MySqlParameter("@s",  newStatus),
                new MySqlParameter("@id", _selectedRequestID)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, prms);
            if (rows > 0)
            {
                MessageBox.Show($"Request #{_selectedRequestID} marked as {newStatus}.",
                    "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRequests();
            }
        }

        // ── Refresh ───────────────────────────────────────────────────────────
        private void btnRefresh_Click(object sender, EventArgs e) => LoadRequests();

        // ── Row click ─────────────────────────────────────────────────────────
        private void dgvRequests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvRequests.Rows[e.RowIndex];
            _selectedRequestID  = Convert.ToInt32(row.Cells["RequestID"].Value);
            lblSelected.Text    = $"Selected Request #{_selectedRequestID}  |  " +
                                  $"User: {row.Cells["Username"].Value}  |  " +
                                  $"Item: {row.Cells["ItemName"].Value}  |  " +
                                  $"Status: {row.Cells["Status"].Value}";
        }

        // ── Logout ────────────────────────────────────────────────────────────
        private void btnLogout_Click(object sender, EventArgs e) => this.Close();

        private void AlertNoSelection()
        {
            MessageBox.Show("Please select a request from the table first.",
                "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
