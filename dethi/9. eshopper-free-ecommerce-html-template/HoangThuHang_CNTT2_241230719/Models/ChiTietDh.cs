using System;
using System.Collections.Generic;

namespace HoangThuHang_CNTT2_241230719.Models;

public partial class ChiTietDh
{
    public string MaDonHang { get; set; } = null!;

    public string MaChiTietSp { get; set; } = null!;

    public int? SoLuongMua { get; set; }

    public decimal? DonGiaBan { get; set; }

    public virtual ChiTietSpban MaChiTietSpNavigation { get; set; } = null!;

    public virtual DonHang MaDonHangNavigation { get; set; } = null!;
}
