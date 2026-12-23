using System;
using System.Collections.Generic;

namespace HoangThuHang_CNTT2_241230719.Models;

public partial class PhanLoaiPhu
{
    public string MaPhanLoaiPhu { get; set; } = null!;

    public string TenPhanLoaiPhu { get; set; } = null!;

    public string? MaPhanLoai { get; set; }

    public virtual PhanLoai? MaPhanLoaiNavigation { get; set; }

    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}
