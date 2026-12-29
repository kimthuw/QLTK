namespace QLTK.GUI
{
    partial class frmQuanLyGiaoDich
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cboSTK = new ComboBox();
            cboLoaiGD = new ComboBox();
            btnThem = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtNoiDung = new TextBox();
            menuStrip1 = new MenuStrip();
            chứToolStripMenuItem = new ToolStripMenuItem();
            mnuGuiTien = new ToolStripMenuItem();
            mnuSoDu = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuBaoCao = new ToolStripMenuItem();
            mnuExcel = new ToolStripMenuItem();
            dgvGiaoDich = new DataGridView();
            txtSoTien = new TextBox();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).BeginInit();
            SuspendLayout();
            // 
            // cboSTK
            // 
            cboSTK.FormattingEnabled = true;
            cboSTK.Location = new Point(69, 38);
            cboSTK.Name = "cboSTK";
            cboSTK.Size = new Size(184, 23);
            cboSTK.TabIndex = 0;
            // 
            // cboLoaiGD
            // 
            cboLoaiGD.FormattingEnabled = true;
            cboLoaiGD.Location = new Point(69, 79);
            cboLoaiGD.Name = "cboLoaiGD";
            cboLoaiGD.Size = new Size(185, 23);
            cboLoaiGD.TabIndex = 1;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(69, 264);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(135, 42);
            btnThem.TabIndex = 3;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 41);
            label1.Name = "label1";
            label1.Size = new Size(27, 15);
            label1.TabIndex = 4;
            label1.Text = "STK";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 82);
            label2.Name = "label2";
            label2.Size = new Size(23, 15);
            label2.TabIndex = 5;
            label2.Text = "GD";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 122);
            label3.Name = "label3";
            label3.Size = new Size(46, 15);
            label3.TabIndex = 6;
            label3.Text = "Số Tiền";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 162);
            label4.Name = "label4";
            label4.Size = new Size(57, 15);
            label4.TabIndex = 7;
            label4.Text = "Nội dung";
            // 
            // txtNoiDung
            // 
            txtNoiDung.Location = new Point(69, 159);
            txtNoiDung.Multiline = true;
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(185, 84);
            txtNoiDung.TabIndex = 8;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { chứToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 9;
            menuStrip1.Text = "menuStrip1";
            // 
            // chứToolStripMenuItem
            // 
            chứToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuGuiTien, mnuSoDu, toolStripSeparator1, mnuBaoCao, mnuExcel });
            chứToolStripMenuItem.Name = "chứToolStripMenuItem";
            chứToolStripMenuItem.Size = new Size(77, 20);
            chứToolStripMenuItem.Text = "Chức năng";
            chứToolStripMenuItem.Click += chứToolStripMenuItem_Click;
            // 
            // mnuGuiTien
            // 
            mnuGuiTien.Name = "mnuGuiTien";
            mnuGuiTien.ShortcutKeys = Keys.F1;
            mnuGuiTien.Size = new Size(212, 22);
            mnuGuiTien.Text = "Các giao dịch Gửi Tiền";
            mnuGuiTien.Click += mnuGuiTien_Click;
            // 
            // mnuSoDu
            // 
            mnuSoDu.Name = "mnuSoDu";
            mnuSoDu.ShortcutKeys = Keys.F2;
            mnuSoDu.Size = new Size(212, 22);
            mnuSoDu.Text = "Số Dư Cuối Kỳ";
            mnuSoDu.Click += mnuSoDu_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(209, 6);
            // 
            // mnuBaoCao
            // 
            mnuBaoCao.Name = "mnuBaoCao";
            mnuBaoCao.ShortcutKeys = Keys.Control | Keys.R;
            mnuBaoCao.Size = new Size(212, 22);
            mnuBaoCao.Text = "Xuất Báo Cáo";
            // 
            // mnuExcel
            // 
            mnuExcel.Name = "mnuExcel";
            mnuExcel.ShortcutKeys = Keys.Control | Keys.P;
            mnuExcel.Size = new Size(212, 22);
            mnuExcel.Text = "Xuất Excel";
            // 
            // dgvGiaoDich
            // 
            dgvGiaoDich.AllowUserToAddRows = false;
            dgvGiaoDich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiaoDich.Location = new Point(301, 41);
            dgvGiaoDich.Name = "dgvGiaoDich";
            dgvGiaoDich.ReadOnly = true;
            dgvGiaoDich.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGiaoDich.Size = new Size(381, 265);
            dgvGiaoDich.TabIndex = 10;
            dgvGiaoDich.CellClick += dgvGiaoDich_CellClick;
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(69, 122);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(184, 23);
            txtSoTien.TabIndex = 12;
            // 
            // frmQuanLyGiaoDich
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 343);
            Controls.Add(txtSoTien);
            Controls.Add(dgvGiaoDich);
            Controls.Add(txtNoiDung);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnThem);
            Controls.Add(cboLoaiGD);
            Controls.Add(cboSTK);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmQuanLyGiaoDich";
            Text = "Quản Lý Giao Dịch";
            Load += frmQuanLyGiaoDich_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboSTK;
        private ComboBox cboLoaiGD;
        private TextBox textBox1;
        private Button btnThem;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtNoiDung;
        private MenuStrip menuStrip1;
        private DataGridView dgvGiaoDich;
        private TextBox txtSoTien;
        private ToolStripMenuItem chứToolStripMenuItem;
        private ToolStripMenuItem mnuGuiTien;
        private ToolStripMenuItem mnuSoDu;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mnuBaoCao;
        private ToolStripMenuItem mnuExcel;
    }
}
