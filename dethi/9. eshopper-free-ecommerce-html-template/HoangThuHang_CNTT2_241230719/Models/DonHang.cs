using System;
using System.Collections.Generic;

namespace HoangThuHang_CNTT2_241230719.Models;

public partial class DonHang
{
    public string MaDonHang { get; set; } = null!;

    public DateTime? NgayDatHang { get; set; }

    public string? MaNguoiDung { get; set; }

    public string? DiaChiGiaoHang { get; set; }

    public string? PtthanhToan { get; set; }

    public string? TinhTrang { get; set; }

    public string? TenNguoiNhanHang { get; set; }

    public string? SoDienThoaiNhanHang { get; set; }

    public decimal? TongTien { get; set; }

    public decimal? GiamGia { get; set; }

    public string? GhiChu { get; set; }

    public virtual ICollection<ChiTietDh> ChiTietDhs { get; set; } = new List<ChiTietDh>();

    public virtual NguoiDung? MaNguoiDungNavigation { get; set; }
}
