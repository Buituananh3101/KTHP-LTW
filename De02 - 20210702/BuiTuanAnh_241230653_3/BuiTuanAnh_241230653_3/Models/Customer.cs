using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BuiTuanAnh_241230653_3.Models;

public partial class Customer
{
    public int Id { get; set; }

    public string Fullname { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;
    [Compare("Password", ErrorMessage = "RePassword phải trùng với Password")]

    public string RePassword { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
