using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace HoangThuHang_241230719.Models;

public partial class HangHoa
{
    public int MaHang { get; set; }

    public int MaLoai { get; set; }
    [Required(ErrorMessage ="Ten hang khong duoc de trong")]
    public string TenHang { get; set; } = null!;
    [Required(ErrorMessage = "Gia hang khong duoc de trong")]
    [Range(100, 5000, ErrorMessage ="Gia phai nam trong gioi han tu 100-5000")]
    public decimal? Gia { get; set; }
    [Required(ErrorMessage = "Ten file anh khong duoc de trong")]
    [RegularExpression(@"^.*\.(ipg|png|gif|tiff)$", ErrorMessage = "Tên file ảnh phải có đuôi: .jpg | .png | .gif | .tiff")]
    public string? Anh { get; set; }

    public virtual LoaiHang MaLoaiNavigation { get; set; } = null!;
}
