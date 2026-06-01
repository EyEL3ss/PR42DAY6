using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Articul { get; set; } = null!;

    public int ProductNameId { get; set; }

    public int UnitId { get; set; }

    public short Price { get; set; }

    public int SupplierId { get; set; }

    public int ManufacturerId { get; set; }

    public int CategoryId { get; set; }

    public int DiscountNow { get; set; }

    public int CountOnPackage { get; set; }

    public string ProductDescription { get; set; } = null!;

    public int ImagePathId { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Image ImagePath { get; set; } = null!;

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual ProductNameList ProductName { get; set; } = null!;

    public virtual Supplier Supplier { get; set; } = null!;

    public virtual Unit Unit { get; set; } = null!;
}
