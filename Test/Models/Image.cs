using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class Image
{
    public int Id { get; set; }

    public string? ImagePath { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
