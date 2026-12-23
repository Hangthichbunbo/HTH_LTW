using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using HoangThuHang_241230719.Models;

namespace HoangThuHang_241230719.Models;

public partial class Chuyen
{
    public int MaChuyen { get; set; }
    [Display(Name ="Max khai thác")]
    public int? MaKhaiThac { get; set; }
    [Display(Name = "Số xe"), Required(ErrorMessage ="Vui long nhap so xe")]
    [RegularExpression(@"[0-9]{2}[A-Za-z][0-9]{3}\.[0-9]{2}", ErrorMessage="So xe phai co dang 29T274.45.")]
    public string? SoXe { get; set; }
    [Display(Name = "Lái xe"), StringLength(50)]
    public string? LaiXe { get; set; }
    [Display(Name = "Phụ xe"), StringLength(50)]
    public string? PhuXe { get; set; }
    [Display(Name = "Ngày giờ")]
    [Range(typeof(DateTime), "1753-01-01", "9999-12-31 23:59:59", ErrorMessage ="Ngay gio nam ngoai gioi han")]
    public DateTime? NgayGio { get; set; }
    [Display(Name = "Tên tệp ảnh"), Required(ErrorMessage ="Vui long nhap ten tep anh"), StringLength(50)]
    [RegularExpression(@"[^\\/:*?""<>|\r\n]+\.(?:[jJ][pP][gG]|[pP][nN][gG]|[gG][iI][fF]|[bB][mM][pP])", ErrorMessage = "Chỉ chấp nhận tên có đuôi jpg, png, gif hoặc bmp.")]

    public string? Anh { get; set; }

    public virtual KhaiThac? MaKhaiThacNavigation { get; set; }
}
