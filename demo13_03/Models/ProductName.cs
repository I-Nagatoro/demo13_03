using System;
using System.Collections.Generic;

namespace demo13_03.Models;

public partial class ProductName
{
    public int ProductNameId { get; set; }

    public string ProductName1 { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
