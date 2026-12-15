using System;
using System.Collections.Generic;

namespace BuiTuanAnh_241230653.Models;

public partial class DonHang
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public DateTime OrderDate { get; set; }

    public string? Address { get; set; }

    public double? Amount { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual KhachHang Customer { get; set; } = null!;
}
