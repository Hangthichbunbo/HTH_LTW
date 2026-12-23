using System;
using System.Collections.Generic;

namespace HoangThuHang_CNTT2_241230719.Models;

public partial class AnhChiTietSp
{
    public string MaAnh { get; set; } = null!;

    public string? MaSptheoMau { get; set; }

    public string? TenFileAnh { get; set; }

    public virtual SptheoMau? MaSptheoMauNavigation { get; set; }
}
