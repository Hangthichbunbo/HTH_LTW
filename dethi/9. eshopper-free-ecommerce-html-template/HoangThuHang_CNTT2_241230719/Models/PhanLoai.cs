using System;
using System.Collections.Generic;

namespace HoangThuHang_CNTT2_241230719.Models;

public partial class PhanLoai
{
    public string MaPhanLoai { get; set; } = null!;

    public string PhanLoaiChinh { get; set; } = null!;

    public virtual ICollection<PhanLoaiPhu> PhanLoaiPhus { get; set; } = new List<PhanLoaiPhu>();

    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}
