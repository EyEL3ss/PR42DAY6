using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class StatusOrder
{
    public int Id { get; set; }

    public string? StatusOrderName { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
