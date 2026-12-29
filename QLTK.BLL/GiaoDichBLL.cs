using QLTK.DAL;
using QLTK.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLTK.BLL
{
    public class GiaoDichBLL
    {
        private readonly GiaoDichDAL dal = new GiaoDichDAL();
        private readonly TaiKhoanBLL tkBLL = new TaiKhoanBLL();

        public List<GiaoDich> LayTatCa()
        {
            return dal.LayTatCa();
        }

        public List<GiaoDich> LayTheoSTK(string stk)
        {
            return dal.LayTheoSTK(stk);
        }

        public List<GiaoDich> LayTheoLoai(bool nhanTien)
        {
            return dal.LayTheoLoai(nhanTien);
        }

        public void Them(string stk, bool nhanTien,
                        int soTien, string noiDung)
        {
            if (soTien < 1 || soTien > 100000000)
                throw new ArgumentException(
                    "Vui lòng nhập số tiền từ 1-100000000!");

            if (tkBLL.TimTheoSTK(stk) == null)
                throw new ArgumentException("Tài khoản không tồn tại.");

            if (noiDung != null && noiDung.Length > 255)
                throw new ArgumentException("Nội dung tối đa 255 ký tự.");

            if (!nhanTien && soTien > tkBLL.SoDuCuoiKy(stk))
                throw new InvalidOperationException(
                    "Tài khoản không đủ số tiền để rút!");

            var gd = new GiaoDich
            {
                STK = stk,
                SoTien = nhanTien ? soTien : -soTien,
                NoiDung = noiDung
            };

            dal.Them(gd);
        }
    }
}
