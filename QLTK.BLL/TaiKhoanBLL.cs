using QLTK.DAL;
using QLTK.DAL.Models;

namespace QLTK.BLL
{
    public class TaiKhoanBLL
    {
        private readonly TaiKhoanDAL dal = new TaiKhoanDAL();
        private readonly GiaoDichDAL gdDal = new GiaoDichDAL();

        public List<TaiKhoan> LayTatCa()
        {
            return dal.LayTatCa();
        }

        public TaiKhoan TimTheoSTK(string stk)
        {
            return dal.TimTheoSTK(stk);
        }

        public decimal SoDuCuoiKy(string stk)
        {
            var tk = dal.TimTheoSTK(stk);
            if (tk == null)
                throw new System.ArgumentException("Tài khoản không tồn tại.");

            return tk.SoDuDauKy + gdDal.TongTien(stk);
        }
    }
}
