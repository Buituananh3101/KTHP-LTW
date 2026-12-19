using System;
using System.Collections.Generic;

namespace BuiTuanAnh_241230653.Models;

public partial class DanhMuc
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? NameVn { get; set; }

    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}
