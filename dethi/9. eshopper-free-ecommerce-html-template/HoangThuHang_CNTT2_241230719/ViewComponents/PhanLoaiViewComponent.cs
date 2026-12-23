using HoangThuHang_CNTT2_241230719.Models;
using Microsoft.AspNetCore.Mvc;

namespace HoangThuHang_CNTT2_241230719.ViewComponents
{
    public class PhanLoaiViewComponent : ViewComponent
    {
        private readonly QLBanDienThoaiContext _context;

        public PhanLoaiViewComponent(
            QLBanDienThoaiContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var ds = _context.PhanLoais.ToList();

            return View(ds);
        }
    }
}