using System;
using System.Collections.Generic;

namespace BuiTuanAnh_241230653.Models;

public partial class ChiTietDonHang
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public string ProductId { get; set; } = null!;

    public double UnitPrice { get; set; }

    public int Quantity { get; set; }

    public virtual DonHang Order { get; set; } = null!;

    public virtual SanPham Product { get; set; } = null!;
}
