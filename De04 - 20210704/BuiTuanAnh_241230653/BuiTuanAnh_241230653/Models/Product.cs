using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BuiTuanAnh_241230653.Models;

public partial class Product
{
    [Required(ErrorMessage = "Vui lòng nhập mã sản phẩm")]
    public string Id { get; set; } = null!;

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Vui lòng nhập đơn giá")]
    [RegularExpression(@"^(100\.\d*[1-9]\d*|(10[1-9]|1[1-9]\d|[2-9]\d{2}|[1-9]\d{3,})(\.\d+)?)$",
        ErrorMessage = "UnitPrice chỉ được nhập số và giá trị phải > 100")]
    public double UnitPrice { get; set; }

    public string? Image { get; set; }

    public bool Available { get; set; }

    public int CategoryId { get; set; }

    public string? Description { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
