namespace OfficeSupplyRequestSystem
{
    partial class AdminModule
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlTop       = new System.Windows.Forms.Panel();
            this.lblTitle     = new System.Windows.Forms.Label();
            this.lblWelcome   = new System.Windows.Forms.Label();
            this.btnLogout    = new System.Windows.Forms.Button();
            this.pnlLegend    = new System.Windows.Forms.Panel();
            this.lblLegend    = new System.Windows.Forms.Label();
            this.lblPending   = new System.Windows.Forms.Label();
            this.lblApproved  = new System.Windows.Forms.Label();
            this.lblRejected  = new System.Windows.Forms.Label();
            this.grpRequests  = new System.Windows.Forms.GroupBox();
            this.dgvRequests  = new System.Windows.Forms.DataGridView();
            this.lblSelected  = new System.Windows.Forms.Label();
            this.pnlActions   = new System.Windows.Forms.Panel();
            this.btnApprove   = new System.Windows.Forms.Button();
            this.btnReject    = new System.Windows.Forms.Button();
            this.btnRefresh   = new System.Windows.Forms.Button();

            this.pnlTop.SuspendLayout();
            this.pnlLegend.SuspendLayout();
            this.grpRequests.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).BeginInit();
            this.pnlActions.SuspendLayout();
            this.SuspendLayout();

            // ── Form ─────────────────────────────────────────────────────────
            this.Text            = "Office Supply Request System — Admin Approval";
            this.Size            = new System.Drawing.Size(900, 620);
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.BackColor       = System.Drawing.Color.FromArgb(240, 244, 248);
            this.Font            = new System.Drawing.Font("Segoe UI", 9F);

            // ── pnlTop ───────────────────────────────────────────────────────
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(30, 90, 168);
            this.pnlTop.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height    = 60;
            this.pnlTop.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle, this.lblWelcome, this.btnLogout });

            this.lblTitle.Text      = "Office Supply Request System";
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.AutoSize  = true;
            this.lblTitle.Location  = new System.Drawing.Point(16, 18);

            this.lblWelcome.Text      = "Admin Panel";
            this.lblWelcome.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(180, 210, 255);
            this.lblWelcome.AutoSize  = true;
            this.lblWelcome.Location  = new System.Drawing.Point(370, 22);
            this.lblWelcome.Name      = "lblWelcome";

            this.btnLogout.Text      = "Logout";
            this.btnLogout.Size      = new System.Drawing.Size(80, 30);
            this.btnLogout.Location  = new System.Drawing.Point(794, 15);
            this.btnLogout.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(190, 50, 50);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Click    += new System.EventHandler(this.btnLogout_Click);

            // ── pnlLegend ────────────────────────────────────────────────────
            this.pnlLegend.Size      = new System.Drawing.Size(860, 38);
            this.pnlLegend.Location  = new System.Drawing.Point(16, 68);
            this.pnlLegend.BackColor = System.Drawing.Color.White;
            this.pnlLegend.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblLegend, this.lblPending, this.lblApproved, this.lblRejected });

            this.lblLegend.Text      = "Status Legend:";
            this.lblLegend.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLegend.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblLegend.AutoSize  = true;
            this.lblLegend.Location  = new System.Drawing.Point(12, 11);

            this.lblPending.Text      = "  Pending  ";
            this.lblPending.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPending.ForeColor = System.Drawing.Color.FromArgb(120, 90, 0);
            this.lblPending.BackColor = System.Drawing.Color.FromArgb(255, 250, 205);
            this.lblPending.AutoSize  = true;
            this.lblPending.Location  = new System.Drawing.Point(110, 10);
            this.lblPending.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.lblApproved.Text      = "  Approved  ";
            this.lblApproved.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblApproved.ForeColor = System.Drawing.Color.FromArgb(0, 100, 40);
            this.lblApproved.BackColor = System.Drawing.Color.FromArgb(200, 240, 210);
            this.lblApproved.AutoSize  = true;
            this.lblApproved.Location  = new System.Drawing.Point(200, 10);
            this.lblApproved.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.lblRejected.Text      = "  Rejected  ";
            this.lblRejected.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRejected.ForeColor = System.Drawing.Color.FromArgb(140, 0, 0);
            this.lblRejected.BackColor = System.Drawing.Color.FromArgb(255, 210, 210);
            this.lblRejected.AutoSize  = true;
            this.lblRejected.Location  = new System.Drawing.Point(306, 10);
            this.lblRejected.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // ── grpRequests ──────────────────────────────────────────────────
            this.grpRequests.Text      = "All Supply Requests";
            this.grpRequests.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpRequests.Size      = new System.Drawing.Size(860, 420);
            this.grpRequests.Location  = new System.Drawing.Point(16, 114);
            this.grpRequests.BackColor = System.Drawing.Color.White;
            this.grpRequests.Controls.Add(this.dgvRequests);

            // ── dgvRequests ──────────────────────────────────────────────────
            this.dgvRequests.Size                        = new System.Drawing.Size(840, 390);
            this.dgvRequests.Location                    = new System.Drawing.Point(8, 22);
            this.dgvRequests.AllowUserToAddRows          = false;
            this.dgvRequests.AllowUserToDeleteRows       = false;
            this.dgvRequests.ReadOnly                    = true;
            this.dgvRequests.SelectionMode               = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequests.MultiSelect                 = false;
            this.dgvRequests.AutoSizeColumnsMode         = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRequests.RowHeadersVisible           = false;
            this.dgvRequests.BackgroundColor             = System.Drawing.Color.White;
            this.dgvRequests.BorderStyle                 = System.Windows.Forms.BorderStyle.None;
            this.dgvRequests.Font                        = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvRequests.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 90, 168);
            this.dgvRequests.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvRequests.ColumnHeadersDefaultCellStyle.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvRequests.EnableHeadersVisualStyles   = false;
            this.dgvRequests.ColumnHeadersHeight         = 38;
            this.dgvRequests.RowTemplate.Height          = 32;
            this.dgvRequests.Name                        = "dgvRequests";
            this.dgvRequests.CellClick                  += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRequests_CellClick);

            // ── lblSelected ──────────────────────────────────────────────────
            this.lblSelected.Text      = "No request selected.";
            this.lblSelected.Font      = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblSelected.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.lblSelected.AutoSize  = false;
            this.lblSelected.Size      = new System.Drawing.Size(600, 22);
            this.lblSelected.Location  = new System.Drawing.Point(16, 540);
            this.lblSelected.Name      = "lblSelected";

            // ── pnlActions ───────────────────────────────────────────────────
            this.pnlActions.Size      = new System.Drawing.Size(250, 42);
            this.pnlActions.Location  = new System.Drawing.Point(622, 534);
            this.pnlActions.BackColor = System.Drawing.Color.Transparent;
            this.pnlActions.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnApprove, this.btnReject, this.btnRefresh });

            // btnApprove
            this.btnApprove.Text      = "✔  Approve";
            this.btnApprove.Size      = new System.Drawing.Size(100, 34);
            this.btnApprove.Location  = new System.Drawing.Point(0, 4);
            StyleAdminButton(this.btnApprove, System.Drawing.Color.FromArgb(30, 140, 80));
            this.btnApprove.Click    += new System.EventHandler(this.btnApprove_Click);

            // btnReject
            this.btnReject.Text      = "✖  Reject";
            this.btnReject.Size      = new System.Drawing.Size(100, 34);
            this.btnReject.Location  = new System.Drawing.Point(106, 4);
            StyleAdminButton(this.btnReject, System.Drawing.Color.FromArgb(190, 50, 50));
            this.btnReject.Click    += new System.EventHandler(this.btnReject_Click);

            // btnRefresh
            this.btnRefresh.Text      = "🔄";
            this.btnRefresh.Size      = new System.Drawing.Size(38, 34);
            this.btnRefresh.Location  = new System.Drawing.Point(212, 4);
            StyleAdminButton(this.btnRefresh, System.Drawing.Color.FromArgb(100, 100, 110));
            this.btnRefresh.Click    += new System.EventHandler(this.btnRefresh_Click);

            // ── Add controls to Form ──────────────────────────────────────────
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.pnlTop, this.pnlLegend, this.grpRequests,
                this.lblSelected, this.pnlActions });

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlLegend.ResumeLayout(false);
            this.pnlLegend.PerformLayout();
            this.grpRequests.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).EndInit();
            this.pnlActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void StyleAdminButton(System.Windows.Forms.Button btn, System.Drawing.Color color)
        {
            btn.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btn.ForeColor = System.Drawing.Color.White;
            btn.BackColor = color;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor    = System.Windows.Forms.Cursors.Hand;
        }

        #endregion

        private System.Windows.Forms.Panel          pnlTop;
        private System.Windows.Forms.Label          lblTitle;
        private System.Windows.Forms.Label          lblWelcome;
        private System.Windows.Forms.Button         btnLogout;
        private System.Windows.Forms.Panel          pnlLegend;
        private System.Windows.Forms.Label          lblLegend;
        private System.Windows.Forms.Label          lblPending;
        private System.Windows.Forms.Label          lblApproved;
        private System.Windows.Forms.Label          lblRejected;
        private System.Windows.Forms.GroupBox       grpRequests;
        private System.Windows.Forms.DataGridView   dgvRequests;
        private System.Windows.Forms.Label          lblSelected;
        private System.Windows.Forms.Panel          pnlActions;
        private System.Windows.Forms.Button         btnApprove;
        private System.Windows.Forms.Button         btnReject;
        private System.Windows.Forms.Button         btnRefresh;
    }
}
