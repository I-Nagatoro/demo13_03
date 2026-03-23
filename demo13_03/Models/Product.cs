using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;

namespace demo13_03.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string Article { get; set; } = null!;

    public int ProductNameId { get; set; }

    public string Unit { get; set; } = null!;

    public decimal Cost { get; set; }

    public int SupplierId { get; set; }

    public int ManufacturerId { get; set; }

    public int CategoryId { get; set; }

    public int Discount { get; set; }

    public int CountInWarehouse { get; set; }

    public string Description { get; set; } = null!;

    public string ImagePath { get; set; } = null!;

    public Bitmap Image
    {
        get
        {
            return new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/" + ImagePath);
        }
    }

    public virtual Category Category { get; set; } = null!;

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual ProductName ProductName { get; set; } = null!;

    public virtual Supplier Supplier { get; set; } = null!;
}
