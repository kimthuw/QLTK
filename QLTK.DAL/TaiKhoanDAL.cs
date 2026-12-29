using Microsoft.EntityFrameworkCore;
using QLTK.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLTK.DAL
{
    public class TaiKhoanDAL
    {
        public List<TaiKhoan> LayTatCa()
        {
            using (var db = new QLTKContext())
                return db.TaiKhoans.AsNoTracking().OrderBy(x => x.STK).ToList();
        }

        public TaiKhoan TimTheoSTK(string stk)
        {
            using (var db = new QLTKContext())
                return db.TaiKhoans.AsNoTracking().FirstOrDefault(x => x.STK == stk);
        }
    }
}
