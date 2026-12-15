using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BuiTuanAnh_241230653.Models;

public partial class KhachHang
{
    public int Id { get; set; }

    public string Fullname { get; set; } = null!;
    [Required(ErrorMessage = "Email không được để trống")]
    [RegularExpression(@"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$",ErrorMessage = "Email phải đúng định dạng (ví dụ: abc@gmail.com)")]
    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string RePassword { get; set; } = null!;

    public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
}
