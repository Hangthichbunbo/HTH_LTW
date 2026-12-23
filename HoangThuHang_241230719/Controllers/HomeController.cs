using HoangThuHang_241230719.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Numerics;

namespace HoangThuHang_241230719.Controllers
{
    public class HomeController(VanTaiHanhKhachContext db) : Controller
    {
        public async Task<IActionResult> Index(string? search, string? start, string? end, int? type)
        {
            search = search?.Trim();
            ViewData["Search"] = search;
            var trips = db.Chuyens.AsNoTracking()
                .Include(c => c.MaKhaiThacNavigation)
                .ThenInclude(k => k!.MaNhaXeNavigation)
                .AsQueryable();

            var places = await db.TinhThanhs.AsNoTracking()
                .OrderBy(t => t.TenTinhThanh)
                .Select(t => new {
                    t.MaTinhThanh,
                    t.TenTinhThanh,
                    Start = t.TuyenMaDiemDauNavigations.Any(),
                    End = t.TuyenMaDiemCuoiNavigations.Any()
                }).ToListAsync();
            ViewBag.Starts = new SelectList(places.Where(t => t.Start), "MaTinhThanh", "TenTinhThanh", start);
            ViewBag.Ends = new SelectList(places.Where(t => t.End), "MaTinhThanh", "TenTinhThanh", end);
            ViewBag.Types = new SelectList(await db.LoaiNhaXes.AsNoTracking().OrderBy(t => t.TenLoaiNx).ToListAsync(),
                "MaLoaiNx", "TenLoaiNx", type);

            if (!string.IsNullOrEmpty(start))
                trips = trips.Where(c => c.MaKhaiThacNavigation!.MaTuyenNavigation!.MaDiemDau == start);
            if (!string.IsNullOrEmpty(end))
                trips = trips.Where(c => c.MaKhaiThacNavigation!.MaTuyenNavigation!.MaDiemCuoi == end);
            if (type.HasValue)
                trips = trips.Where(c => c.MaKhaiThacNavigation!.MaNhaXeNavigation!.MaLoaiNx == type);

            if (!string.IsNullOrEmpty(search))
                trips = trips.Where(c => c.SoXe!.Contains(search) ||
                    c.MaKhaiThacNavigation!.MaNhaXeNavigation!.TenNhaXe!.Contains(search));

            return View(await trips.OrderByDescending(c => c.MaKhaiThacNavigation!.MaNhaXeNavigation!.TenNhaXe)
                .ThenBy(c => c.NgayGio).ThenBy(c => c.MaChuyen).ToListAsync());
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var trip = await db.Chuyens.FindAsync(id);
            return trip == null ? NotFound() : View(trip);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaKhaiThac,SoXe,LaiXe,PhuXe,NgayGio,Anh")] Chuyen input)
        {
            var trip = await db.Chuyens.FindAsync(id);
            if (trip == null) return NotFound();

            if (input.MaKhaiThac is int code && !await db.KhaiThacs.AnyAsync(k => k.MaKhaiThac == code))
                ModelState.AddModelError(nameof(input.MaKhaiThac), "Mã khai thác không tồn tại.");

            input.MaChuyen = id;
            if (!ModelState.IsValid) return View(input);

            db.Entry(trip).CurrentValues.SetValues(input);
            await db.SaveChangesAsync();
            TempData["Success"] = $"Đã cập nhật chuyến xe {trip.SoXe}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, string? search)
        {
            var trip = await db.Chuyens.FindAsync(id);
            if (trip == null) return NotFound();

            if (await db.DatVes.AnyAsync(v => v.MaChuyen == id))
            {
                TempData["Error"] = "Không thể xóa chuyến đã có khách đặt vé.";
                return RedirectToAction(nameof(Index), new { search });
            }

            db.Chuyens.Remove(trip);
            try
            {
                await db.SaveChangesAsync();
                TempData["Success"] = $"Đã xóa chuyến xe {trip.SoXe}.";
            }
            catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 547 })
            {
                TempData["Error"] = "Không thể xóa vì chuyến xe có dữ liệu liên quan.";
            }
            return RedirectToAction(nameof(Index), new { search });
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() =>
            View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
