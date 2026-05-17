using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace OfficeSupplyRequestSystem
{
    public partial class UserModule : Form
    {
        private int    _userID;
        private string _username;
        private int    _selectedItemID = -1;   // -1 = no selection

        public UserModule(int userID, string username)
        {
            InitializeComponent();
            _userID   = userID;
            _username = username;
            lblWelcome.Text = $"Welcome, {username}!";
            LoadItems();
        }

        // ── Load items belonging to this user ─────────────────────────────────
        private void LoadItems()
        {
            string query = @"SELECT ItemID, ItemName, Quantity, Description
                             FROM Items WHERE UserID = @uid ORDER BY ItemID";
            MySqlParameter[] prms = { new MySqlParameter("@uid", _userID) };
            DataTable dt = DatabaseHelper.ExecuteQuery(query, prms);
            dgvItems.DataSource = dt;

            // Style columns
            if (dgvItems.Columns.Count > 0)
            {
                dgvItems.Columns["ItemID"].HeaderText      = "ID";
                dgvItems.Columns["ItemID"].Width           = 50;
                dgvItems.Columns["ItemName"].HeaderText    = "Item Name";
                dgvItems.Columns["ItemName"].Width         = 180;
                dgvItems.Columns["Quantity"].HeaderText    = "Qty";
                dgvItems.Columns["Quantity"].Width         = 60;
                dgvItems.Columns["Description"].HeaderText = "Description";
                dgvItems.Columns["Description"].AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        // ── Add ───────────────────────────────────────────────────────────────
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string query = @"INSERT INTO Items (UserID, ItemName, Quantity, Description)
                             VALUES (@uid, @name, @qty, @desc)";
            MySqlParameter[] prms = {
                new MySqlParameter("@uid",  _userID),
                new MySqlParameter("@name", txtItemName.Text.Trim()),
                new MySqlParameter("@qty",  (int)nudQuantity.Value),
                new MySqlParameter("@desc", rtbDescription.Text.Trim())
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, prms);
            if (rows > 0)
            {
                MessageBox.Show("Item added successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadItems();
            }
        }

        // ── Update ────────────────────────────────────────────────────────────
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedItemID < 0)
            {
                MessageBox.Show("Please select an item to update.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInputs()) return;

            string query = @"UPDATE Items SET ItemName=@name, Quantity=@qty, Description=@desc
                             WHERE ItemID=@id AND UserID=@uid";
            MySqlParameter[] prms = {
                new MySqlParameter("@name", txtItemName.Text.Trim()),
                new MySqlParameter("@qty",  (int)nudQuantity.Value),
                new MySqlParameter("@desc", rtbDescription.Text.Trim()),
                new MySqlParameter("@id",   _selectedItemID),
                new MySqlParameter("@uid",  _userID)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, prms);
            if (rows > 0)
            {
                MessageBox.Show("Item updated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadItems();
            }
        }

        // ── Delete ────────────────────────────────────────────────────────────
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedItemID < 0)
            {
                MessageBox.Show("Please select an item to delete.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show(
                "Are you sure you want to delete this item?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                // Delete related requests first (FK constraint)
                DatabaseHelper.ExecuteNonQuery(
                    "DELETE FROM Requests WHERE ItemID = @id",
                    new[] { new MySqlParameter("@id", _selectedItemID) });

                int rows = DatabaseHelper.ExecuteNonQuery(
                    "DELETE FROM Items WHERE ItemID=@id AND UserID=@uid",
                    new[] {
                        new MySqlParameter("@id",  _selectedItemID),
                        new MySqlParameter("@uid", _userID)
                    });

                if (rows > 0)
                {
                    MessageBox.Show("Item deleted.", "Deleted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadItems();
                }
            }
        }

        // ── Clear ─────────────────────────────────────────────────────────────
        private void btnClear_Click(object sender, EventArgs e) => ClearInputs();

        // ── Submit Request ────────────────────────────────────────────────────
        private void btnSubmitRequest_Click(object sender, EventArgs e)
        {
            if (_selectedItemID < 0)
            {
                MessageBox.Show("Please select an item to submit a request for.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if there's already a Pending request for this item
            object existing = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Requests WHERE ItemID=@id AND Status='Pending'",
                new[] { new MySqlParameter("@id", _selectedItemID) });

            if (existing != null && Convert.ToInt32(existing) > 0)
            {
                MessageBox.Show("A pending request already exists for this item.",
                    "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"INSERT INTO Requests (UserID, ItemID, Status)
                             VALUES (@uid, @iid, 'Pending')";
            MySqlParameter[] prms = {
                new MySqlParameter("@uid", _userID),
                new MySqlParameter("@iid", _selectedItemID)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, prms);
            if (rows > 0)
                MessageBox.Show("Request submitted successfully! Status: Pending.",
                    "Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ── DataGridView row selected ─────────────────────────────────────────
        private void dgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvItems.Rows[e.RowIndex];
            _selectedItemID     = Convert.ToInt32(row.Cells["ItemID"].Value);
            txtItemName.Text    = row.Cells["ItemName"].Value.ToString();
            nudQuantity.Value   = Convert.ToInt32(row.Cells["Quantity"].Value);
            rtbDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
        }

        // ── Logout ────────────────────────────────────────────────────────────
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();   // LoginForm will reappear because of FormClosed event chain
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                MessageBox.Show("Item name is required.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtItemName.Focus();
                return false;
            }
            return true;
        }

        private void ClearInputs()
        {
            txtItemName.Clear();
            nudQuantity.Value   = 1;
            rtbDescription.Clear();
            _selectedItemID     = -1;
            dgvItems.ClearSelection();
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
