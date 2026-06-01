using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class ProductNameList
{
    public int Id { get; set; }

    public string ProductName { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
