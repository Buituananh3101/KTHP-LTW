using System;
using System.Collections.Generic;

namespace BuiTuanAnh_241230653_1.Models;

public partial class NavItem
{
    public int Id { get; set; }

    public string NavName { get; set; } = null!;

    public string? NavNameVn { get; set; }
}
