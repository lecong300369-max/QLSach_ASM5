namespace QLSach_ASM5
{
    partial class FormThongKeSach
    {
        private System.ComponentModel.IContainer? components = null;
        private System.Windows.Forms.Panel pnlGiay = null!;
        private System.Windows.Forms.Label lblTieuDe = null!;
        private System.Windows.Forms.DataGridView dgvBaoCao = null!;
        private System.Windows.Forms.Button btnInBaoCao = null!;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlGiay = new Panel();
            dgvBaoCao = new DataGridView();
            lblTieuDe = new Label();
            dataGridView1 = new DataGridView();
            btnInBaoCao = new Button();
            pnlGiay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // pnlGiay
            // 
            pnlGiay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGiay.BackColor = Color.White;
            pnlGiay.BorderStyle = BorderStyle.FixedSingle;
            pnlGiay.Controls.Add(dgvBaoCao);
            pnlGiay.Controls.Add(lblTieuDe);
            pnlGiay.Controls.Add(dataGridView1);
            pnlGiay.Location = new Point(23, 21);
            pnlGiay.Margin = new Padding(3, 4, 3, 4);
            pnlGiay.Name = "pnlGiay";
            pnlGiay.Size = new Size(777, 506);
            pnlGiay.TabIndex = 1;
            // 
            // dgvBaoCao
            // 
            dgvBaoCao.AllowUserToAddRows = false;
            dgvBaoCao.AllowUserToDeleteRows = false;
            dgvBaoCao.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBaoCao.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvBaoCao.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvBaoCao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBaoCao.Location = new Point(27, 96);
            dgvBaoCao.Margin = new Padding(3, 4, 3, 4);
            dgvBaoCao.Name = "dgvBaoCao";
            dgvBaoCao.ReadOnly = true;
            dgvBaoCao.RowHeadersVisible = false;
            dgvBaoCao.RowHeadersWidth = 51;
            dgvBaoCao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBaoCao.Size = new Size(720, 376);
            dgvBaoCao.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.Location = new Point(18, 27);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(738, 53);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "Thống kê sách theo năm";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(27, 96);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(720, 376);
            dataGridView1.TabIndex = 2;
            // 
            // btnInBaoCao
            // 
            btnInBaoCao.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnInBaoCao.BackColor = Color.RoyalBlue;
            btnInBaoCao.FlatAppearance.BorderSize = 0;
            btnInBaoCao.FlatStyle = FlatStyle.Flat;
            btnInBaoCao.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnInBaoCao.ForeColor = Color.White;
            btnInBaoCao.Location = new Point(640, 544);
            btnInBaoCao.Margin = new Padding(3, 4, 3, 4);
            btnInBaoCao.Name = "btnInBaoCao";
            btnInBaoCao.Size = new Size(160, 45);
            btnInBaoCao.TabIndex = 0;
            btnInBaoCao.Text = "Xem trước / In";
            btnInBaoCao.UseVisualStyleBackColor = false;
            btnInBaoCao.Click += btnInBaoCao_Click;
            // 
            // FormThongKeSach
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(823, 608);
            Controls.Add(btnInBaoCao);
            Controls.Add(pnlGiay);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormThongKeSach";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thống kê";
            Load += FormThongKeSach_Load;
            pnlGiay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        private DataGridView dataGridView1;
    }
}
