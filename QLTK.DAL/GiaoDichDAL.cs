using Microsoft.EntityFrameworkCore;
using QLTK.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLTK.DAL
{
    public class GiaoDichDAL
    {
        public List<GiaoDich> LayTatCa()
        {
            using (var db = new QLTKContext())
                return db.GiaoDiches.AsNoTracking()
                    .OrderBy(x => x.Id).ToList();
        }

        public List<GiaoDich> LayTheoSTK(string stk)
        {
            using (var db = new QLTKContext())
                return db.GiaoDiches.AsNoTracking()
                    .Where(x => x.STK == stk)
                    .OrderBy(x => x.Id).ToList();
        }

        public List<GiaoDich> LayTheoLoai(bool nhanTien)
        {
            using (var db = new QLTKContext())
            {
                var q = db.GiaoDiches.AsNoTracking();
                q = nhanTien
                    ? q.Where(x => x.SoTien > 0)
                    : q.Where(x => x.SoTien < 0);

                return q.OrderBy(x => x.Id).ToList();
            }
        }

        public long TongTien(string stk)
        {
            using (var db = new QLTKContext())
                return db.GiaoDiches
                    .Where(x => x.STK == stk)
                    .Sum(x => (long?)x.SoTien) ?? 0L;
        }

        public void Them(GiaoDich gd)
        {
            using (var db = new QLTKContext())
            {
                db.GiaoDiches.Add(gd);
                db.SaveChanges();
            }
        }
    }
}
