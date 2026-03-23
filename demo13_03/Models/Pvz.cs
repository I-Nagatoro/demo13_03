using System;
using System.Collections.Generic;

namespace demo13_03.Models;

public partial class Pvz
{
    public int PvzId { get; set; }

    public string PvzAddress { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
