using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class Order
{
    public int Id { get; set; }

    public string Articule { get; set; } = null!;

    public DateOnly OrderDate { get; set; }

    public DateOnly DeliverDate { get; set; }

    public int PvzAddressId { get; set; }

    public int NameId { get; set; }

    public int Code { get; set; }

    public int StatusId { get; set; }

    public virtual Pvz PvzAddress { get; set; } = null!;

    public virtual Status Status { get; set; } = null!;
}
