using System;
using System.Collections.Generic;

namespace HoangThuHang_CNTT2_241230719.Models;

public partial class SptheoMau
{
    public string MaSptheoMau { get; set; } = null!;

    public string? MaSanPham { get; set; }

    public string? MaMau { get; set; }

    public virtual ICollection<AnhChiTietSp> AnhChiTietSps { get; set; } = new List<AnhChiTietSp>();

    public virtual ICollection<ChiTietSpban> ChiTietSpbans { get; set; } = new List<ChiTietSpban>();

    public virtual MauSac? MaMauNavigation { get; set; }

    public virtual SanPham? MaSanPhamNavigation { get; set; }
}
