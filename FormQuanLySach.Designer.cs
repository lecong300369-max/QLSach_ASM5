namespace QLSach_ASM5
{
    partial class FormQuanLySach
    {
        private System.ComponentModel.IContainer? components = null;
        private System.Windows.Forms.MenuStrip menuStripChinh = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKe = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKeTheoNam = null!;
        private System.Windows.Forms.Label lblTieuDe = null!;
        private System.Windows.Forms.GroupBox grpThongTin = null!;
        private System.Windows.Forms.Label lblMaSach = null!;
        private System.Windows.Forms.TextBox txtMaSach = null!;
        private System.Windows.Forms.Label lblTenSach = null!;
        private System.Windows.Forms.TextBox txtTenSach = null!;
        private System.Windows.Forms.Label lblNamXB = null!;
        private System.Windows.Forms.TextBox txtNamXB = null!;
        private System.Windows.Forms.Label lblTheLoai = null!;
        private System.Windows.Forms.ComboBox cboTheLoai = null!;
        private System.Windows.Forms.Button btnThem = null!;
        private System.Windows.Forms.Button btnSua = null!;
        private System.Windows.Forms.Button btnXoa = null!;
        private System.Windows.Forms.TextBox txtTimKiem = null!;
        private System.Windows.Forms.DataGridView dgvSach = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStripChinh = new System.Windows.Forms.MenuStrip();
            mnuThongKe = new System.Windows.Forms.ToolStripMenuItem();
            mnuThongKeTheoNam = new System.Windows.Forms.ToolStripMenuItem();
            lblTieuDe = new System.Windows.Forms.Label();
            grpThongTin = new System.Windows.Forms.GroupBox();
            btnXoa = new System.Windows.Forms.Button();
            btnSua = new System.Windows.Forms.Button();
            btnThem = new System.Windows.Forms.Button();
            cboTheLoai = new System.Windows.Forms.ComboBox();
            lblTheLoai = new System.Windows.Forms.Label();
            txtNamXB = new System.Windows.Forms.TextBox();
            lblNamXB = new System.Windows.Forms.Label();
            txtTenSach = new System.Windows.Forms.TextBox();
            lblTenSach = new System.Windows.Forms.Label();
            txtMaSach = new System.Windows.Forms.TextBox();
            lblMaSach = new System.Windows.Forms.Label();
            txtTimKiem = new System.Windows.Forms.TextBox();
            dgvSach = new System.Windows.Forms.DataGridView();
            menuStripChinh.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSach).BeginInit();
            SuspendLayout();

            // menuStripChinh
            menuStripChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuThongKe });
            menuStripChinh.Location = new System.Drawing.Point(0, 0);
            menuStripChinh.Name = "menuStripChinh";
            menuStripChinh.Size = new System.Drawing.Size(900, 24);
            menuStripChinh.TabIndex = 0;

            mnuThongKe.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuThongKeTheoNam });
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.Text = "Thống kê";

            mnuThongKeTheoNam.Name = "mnuThongKeTheoNam";
            mnuThongKeTheoNam.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P;
            mnuThongKeTheoNam.Text = "Thống kê sách theo năm";
            mnuThongKeTheoNam.Click += mnuThongKeTheoNam_Click;

            // lblTieuDe
            lblTieuDe.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblTieuDe.ForeColor = System.Drawing.Color.RoyalBlue;
            lblTieuDe.Location = new System.Drawing.Point(12, 32);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new System.Drawing.Size(876, 36);
            lblTieuDe.Text = "Quản Lý Thông Tin Sách";
            lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // grpThongTin
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(cboTheLoai);
            grpThongTin.Controls.Add(lblTheLoai);
            grpThongTin.Controls.Add(txtNamXB);
            grpThongTin.Controls.Add(lblNamXB);
            grpThongTin.Controls.Add(txtTenSach);
            grpThongTin.Controls.Add(lblTenSach);
            grpThongTin.Controls.Add(txtMaSach);
            grpThongTin.Controls.Add(lblMaSach);
            grpThongTin.Location = new System.Drawing.Point(16, 82);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new System.Drawing.Size(288, 280);
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin sách";

            lblMaSach.AutoSize = true;
            lblMaSach.Location = new System.Drawing.Point(16, 34);
            lblMaSach.Text = "Mã sách:";

            txtMaSach.Location = new System.Drawing.Point(92, 31);
            txtMaSach.MaxLength = 10;
            txtMaSach.Size = new System.Drawing.Size(176, 23);

            lblTenSach.AutoSize = true;
            lblTenSach.Location = new System.Drawing.Point(16, 72);
            lblTenSach.Text = "Tên Sách:";

            txtTenSach.Location = new System.Drawing.Point(92, 69);
            txtTenSach.Size = new System.Drawing.Size(176, 23);

            lblNamXB.AutoSize = true;
            lblNamXB.Location = new System.Drawing.Point(16, 110);
            lblNamXB.Text = "Năm XB:";

            txtNamXB.Location = new System.Drawing.Point(92, 107);
            txtNamXB.Size = new System.Drawing.Size(100, 23);

            lblTheLoai.AutoSize = true;
            lblTheLoai.Location = new System.Drawing.Point(16, 148);
            lblTheLoai.Text = "Thể loại:";

            cboTheLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboTheLoai.Location = new System.Drawing.Point(92, 145);
            cboTheLoai.Size = new System.Drawing.Size(176, 23);

            btnThem.Location = new System.Drawing.Point(16, 198);
            btnThem.Size = new System.Drawing.Size(78, 32);
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;

            btnSua.Location = new System.Drawing.Point(104, 198);
            btnSua.Size = new System.Drawing.Size(78, 32);
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;

            btnXoa.Location = new System.Drawing.Point(190, 198);
            btnXoa.Size = new System.Drawing.Size(78, 32);
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;

            // txtTimKiem
            txtTimKiem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            txtTimKiem.Location = new System.Drawing.Point(654, 82);
            txtTimKiem.PlaceholderText = "Tìm mã, tên, năm XB...";
            txtTimKiem.Size = new System.Drawing.Size(228, 23);
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;

            // dgvSach
            dgvSach.AllowUserToAddRows = false;
            dgvSach.AllowUserToDeleteRows = false;
            dgvSach.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSach.Location = new System.Drawing.Point(320, 114);
            dgvSach.MultiSelect = false;
            dgvSach.ReadOnly = true;
            dgvSach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSach.Size = new System.Drawing.Size(562, 248);
            dgvSach.CellClick += dgvSach_CellClick;

            // FormQuanLySach
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(900, 386);
            Controls.Add(dgvSach);
            Controls.Add(txtTimKiem);
            Controls.Add(grpThongTin);
            Controls.Add(lblTieuDe);
            Controls.Add(menuStripChinh);
            MainMenuStrip = menuStripChinh;
            Name = "FormQuanLySach";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Quản Lý Sách";
            Load += FormQuanLySach_Load;
            menuStripChinh.ResumeLayout(false);
            menuStripChinh.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSach).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
