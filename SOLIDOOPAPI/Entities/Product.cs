using System;
using System.Collections.Generic;

namespace SOLIDOOPAPI.Entities;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public int ProductTypeId { get; set; }

    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public virtual ProductType ProductType { get; set; } = null!;
}
