using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace HoangThuHang_CNTT2_241230719.Models
{
    [ModelMetadataType(typeof(SanPhamMetadata))]
    public partial class SanPham
    {
    }

    public class SanPhamMetadata
    {
        [Display(Name = "Mã sản phẩm")]
        public string MaSanPham { get; set; }

        [Display(Name = "Tên sản phẩm")]
        [Required(ErrorMessage = "Phải nhập tên sản phẩm")]
        [RegularExpression(
            @"^\p{L}[\p{L}0-9 +]*$",
            ErrorMessage = "Tên phải bắt đầu bằng chữ cái, chỉ chứa chữ, số, khoảng trắng và dấu +")]
        public string TenSanPham { get; set; }

        [Display(Name = "Phân loại chính")]
        public string MaPhanLoai { get; set; }

        [Display(Name = "Giá nhập")]
        [Required(ErrorMessage = "Phải nhập giá")]
        [Range(1000000, double.MaxValue,
            ErrorMessage = "Giá nhập phải từ 1.000.000 trở lên")]
        public decimal? GiaNhap { get; set; }

        [Display(Name = "Đơn giá bán nhỏ nhất")]
        [Required(ErrorMessage = "Phải nhập giá")]
        [Range(1000000, double.MaxValue,
            ErrorMessage = "Giá phải từ 1.000.000 trở lên")]
        public decimal? DonGiaBanNhoNhat { get; set; }

        [Display(Name = "Đơn giá bán lớn nhất")]
        [Required(ErrorMessage = "Phải nhập giá")]
        [Range(1000000, double.MaxValue,
            ErrorMessage = "Giá phải từ 1.000.000 trở lên")]
        public decimal? DonGiaBanLonNhat { get; set; }

        [Display(Name = "Trạng thái")]
        public bool? TrangThai { get; set; }

        [Display(Name = "Mô tả ngắn")]
        public string MoTaNgan { get; set; }

        [Display(Name = "Ảnh đại diện")]
        public string AnhDaiDien { get; set; }

        [Display(Name = "Nổi bật")]
        public bool? NoiBat { get; set; }

        [Display(Name = "Phân loại phụ")]
        public string MaPhanLoaiPhu { get; set; }
    }
}
