namespace QLTK.GUI
{
    partial class frmSaoKe
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cboSTK = new ComboBox();
            button1 = new Button();
            reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            label1 = new Label();
            btnXem = new Button();
            pnlReport = new Panel();
            SuspendLayout();
            // 
            // cboSTK
            // 
            cboSTK.FormattingEnabled = true;
            cboSTK.Location = new Point(66, 51);
            cboSTK.Name = "cboSTK";
            cboSTK.Size = new Size(121, 23);
            cboSTK.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(113, 285);
            button1.Name = "button1";
            button1.Size = new Size(8, 8);
            button1.TabIndex = 1;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // reportViewer1
            // 
            reportViewer1.Location = new Point(0, 0);
            reportViewer1.Name = "ReportViewer";
            reportViewer1.ServerReport.BearerToken = null;
            reportViewer1.Size = new Size(396, 246);
            reportViewer1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 54);
            label1.Name = "label1";
            label1.Size = new Size(27, 15);
            label1.TabIndex = 2;
            label1.Text = "STK";
            label1.Click += label1_Click;
            // 
            // btnXem
            // 
            btnXem.Location = new Point(66, 96);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(104, 33);
            btnXem.TabIndex = 3;
            btnXem.Text = "Xem";
            btnXem.UseVisualStyleBackColor = true;
            // 
            // pnlReport
            // 
            pnlReport.Dock = DockStyle.Bottom;
            pnlReport.Location = new Point(0, 148);
            pnlReport.Name = "pnlReport";
            pnlReport.Size = new Size(688, 209);
            pnlReport.TabIndex = 4;
            // 
            // frmSaoKe
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 357);
            Controls.Add(pnlReport);
            Controls.Add(btnXem);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(cboSTK);
            Name = "frmSaoKe";
            Text = "Thống Kê";
            Load += frmSaoKe_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboSTK;
        private Button button1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private Label label1;
        private Button btnXem;
        private Panel pnlReport;
    }
}