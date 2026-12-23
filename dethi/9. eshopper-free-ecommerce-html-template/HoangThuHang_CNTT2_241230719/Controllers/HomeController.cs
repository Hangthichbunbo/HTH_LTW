using HoangThuHang_CNTT2_241230719.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace HoangThuHang_CNTT2_241230719.Controllers
{
    public class HomeController : Controller
    {
        private readonly QLBanDienThoaiContext _context;
        public HomeController(QLBanDienThoaiContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var ds = _context.SanPhams
                .Include(x => x.MaPhanLoaiNavigation)
                .ToList();

            return View(ds);
        }
        public IActionResult SanPhamTheoLoai(string id)
        {
            var ds = _context.SanPhams
                .Include(x => x.MaPhanLoaiNavigation)
                .Where(x => x.MaPhanLoai == id)
                .ToList();

            return PartialView("_DanhSachSanPham", ds);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
