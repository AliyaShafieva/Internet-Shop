using System;
using System.Collections.Generic;

namespace Internet_Shop;

public partial class ProductAttribute
{
    public int Id { get; set; }

    public int IdProduct { get; set; }

    public int IdAttribute { get; set; }

    public string? ValueStr { get; set; }
}
