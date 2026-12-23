using System;
using System.Collections.Generic;

namespace HoangThuHang_241230719.Models;

public partial class LoaiNhaXe
{
    public int MaLoaiNx { get; set; }

    public string? TenLoaiNx { get; set; }

    public virtual ICollection<NhaXe> NhaXes { get; set; } = new List<NhaXe>();
}
