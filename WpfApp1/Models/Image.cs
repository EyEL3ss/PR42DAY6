using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class Image
{
    public int Id { get; set; }

    public string ImagePath { get; set; } = null!;

    public string ImageDisplay
    {
        get
        {
            return $"/Images/{ImagePath}";
        }
    }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
