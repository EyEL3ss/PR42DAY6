using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class Order
{
    public int Id { get; set; }

    public string ArticulOrder { get; set; } = null!;

    public string DateOfOrder { get; set; } = null!;

    public DateOnly DateOfDeliver { get; set; }

    public int AddressOfPvz { get; set; }

    public int FullNameId { get; set; }

    public int CodeAccept { get; set; }

    public int StatusOrderId { get; set; }

    public virtual Pvz AddressOfPvzNavigation { get; set; } = null!;

    public virtual User FullName { get; set; } = null!;

    public virtual StatusOrder StatusOrder { get; set; } = null!;
}
