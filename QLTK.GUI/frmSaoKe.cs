using Microsoft.Reporting.WinForms;
using QLTK.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLTK.GUI
{
    public partial class frmSaoKe : Form
    {
        private readonly TaiKhoanBLL tkBLL = new();
        private readonly GiaoDichBLL gdBLL = new();

        
        public frmSaoKe()
        {
            InitializeComponent();
            reportViewer1.Dock = DockStyle.Fill;
            pnlReport.Controls.Add(reportViewer1);
            btnXem.Click += btnXem_Click;
        }

        private void frmSaoKe_Load(object sender, EventArgs e)
        {
            cboSTK.DropDownStyle =ComboBoxStyle.DropDownList;

            cboSTK.DisplayMember = "STK";
            cboSTK.ValueMember = "STK";
            cboSTK.DataSource = tkBLL.LayTatCa();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnXem_Click(
           object? sender, EventArgs e)
        {
            if (cboSTK.SelectedValue is not string stk)
            {
                MessageBox.Show("Vui lòng chọn số tài khoản!");
                return;
            }

            var tk = tkBLL.TimTheoSTK(stk);

            if (tk == null)
            {
                MessageBox.Show("Không tìm thấy tài khoản!");
                return;
            }

            var ds = gdBLL.LayTheoSTK(stk)
                .Select(x => new SaoKeRow
                {
                    Id = x.Id,
                    SoTien = x.SoTien,
                    NoiDung = x.NoiDung
                })
                .ToList();

            string path = Path.Combine(
                Application.StartupPath,
                "Reports",
                "SaoKe.rdlc");

            if (!File.Exists(path))
            {
                MessageBox.Show("Không tìm thấy file SaoKe.rdlc");
                return;
            }

            try
            {
                reportViewer1.Reset();

                reportViewer1.ProcessingMode =
                    ProcessingMode.Local;

                reportViewer1.LocalReport.ReportPath = path;

                reportViewer1.LocalReport.DataSources.Clear();

                reportViewer1.LocalReport.DataSources.Add(
                    new ReportDataSource("dsSaoKe", ds));

                reportViewer1.LocalReport.SetParameters(
                    new ReportParameter[]
                    {
                        new ReportParameter("TenNH", tk.TenNH),
                        new ReportParameter("STK", stk)
                    });

                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
