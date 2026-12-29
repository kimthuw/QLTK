using QLTK.BLL;
using QLTK.DAL.Models;

namespace QLTK.GUI
{
    public partial class frmQuanLyGiaoDich : Form
    {
        private readonly TaiKhoanBLL tkBLL = new TaiKhoanBLL();
        private readonly GiaoDichBLL gdBLL = new GiaoDichBLL();
        private bool dangNap;
        public frmQuanLyGiaoDich()
        {
            InitializeComponent();
        }

        private void chứToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        public class DongGiaoDich
        {
            public int Id { get; set; }
            public string LoaiGD { get; set; }
            public long SoTien { get; set; }
            public string NoiDung { get; set; }
            public string STK { get; set; }
        }

        private void HienThi(List<GiaoDich> ds)
        {
            dangNap = true;

            dgvGiaoDich.DataSource = ds.Select(x => new DongGiaoDich
            {
                Id = x.Id,
                LoaiGD = x.SoTien > 0 ? "Nhận tiền" : "Rút tiền",
                SoTien = Math.Abs((long)x.SoTien),
                NoiDung = x.NoiDung,
                STK = x.STK
            }).ToList();

            // STK giữ lại để xử lý khi chọn dòng.
            if (dgvGiaoDich.Columns["STK"] != null)
                dgvGiaoDich.Columns["STK"].Visible = false;

            dgvGiaoDich.Columns["LoaiGD"].HeaderText = "Loại GD";
            dgvGiaoDich.Columns["SoTien"].HeaderText = "Số tiền";
            dgvGiaoDich.Columns["NoiDung"].HeaderText = "Nội dung";
            dgvGiaoDich.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dangNap = false;
        }

        private void NapMacDinh()
        {
            dangNap = true;

            if (cboSTK.Items.Count > 0)
                cboSTK.SelectedIndex = 0;

            cboLoaiGD.SelectedIndex = 0;
            txtSoTien.Clear();
            txtNoiDung.Clear();

            dangNap = false;
            HienThi(gdBLL.LayTatCa());
        }

        private void frmQuanLyGiaoDich_Load(object sender, EventArgs e)
        {
            dangNap = true;

            cboSTK.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSTK.DataSource = tkBLL.LayTatCa();
            cboSTK.DisplayMember = "STK";
            cboSTK.ValueMember = "STK";

            cboLoaiGD.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiGD.Items.Clear();
            cboLoaiGD.Items.Add("Nhận tiền");
            cboLoaiGD.Items.Add("Rút tiền");

            dgvGiaoDich.ReadOnly = true;
            dgvGiaoDich.AllowUserToAddRows = false;
            dgvGiaoDich.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            txtNoiDung.Multiline = true;
            txtNoiDung.MaxLength = 255;

            dangNap = false;
            NapMacDinh();

            mnuGuiTien.ShortcutKeys = Keys.F1;
            mnuSoDu.ShortcutKeys = Keys.F2;
            mnuBaoCao.ShortcutKeys = Keys.Control | Keys.R;
            mnuExcel.ShortcutKeys = Keys.Control | Keys.E;
        }

        private void dgvGiaoDich_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dangNap || e.RowIndex < 0) return;

            var dong = dgvGiaoDich.Rows[e.RowIndex]
                                  .DataBoundItem as DongGiaoDich;

            if (dong == null) return;

            cboSTK.SelectedValue = dong.STK;
            cboLoaiGD.SelectedIndex =
                dong.LoaiGD == "Nhận tiền" ? 0 : 1;

            txtSoTien.Text = dong.SoTien.ToString();
            txtNoiDung.Text = dong.NoiDung ?? "";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboSTK.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản!");
                return;
            }

            if (!int.TryParse(txtSoTien.Text.Trim(), out int soTien)
                || soTien < 1 || soTien > 100000000)
            {
                MessageBox.Show(
                    "Vui lòng nhập số tiền từ 1-100000000!");
                txtSoTien.Focus();
                return;
            }

            try
            {
                string stk = cboSTK.SelectedValue.ToString();
                bool nhanTien = cboLoaiGD.SelectedIndex == 0;

                gdBLL.Them(stk, nhanTien, soTien, txtNoiDung.Text.Trim());

                MessageBox.Show("Thêm mới giao dịch thành công!");
                NapMacDinh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void mnuGuiTien_Click(object sender, EventArgs e)
        {
            HienThi(gdBLL.LayTheoLoai(true));
        }

        private void mnuSoDu_Click(object sender, EventArgs e)
        {
            var ds = tkBLL.LayTatCa();

            string noiDung = "Số dư cuối kỳ:\n";
            int stt = 1;

            foreach (var tk in ds)
            {
                decimal soDu = tkBLL.SoDuCuoiKy(tk.STK);

                noiDung += $"{stt++}. TK {tk.STK} - SĐCK: {soDu}\n";
            }

            MessageBox.Show(noiDung);
        }
    }
}

