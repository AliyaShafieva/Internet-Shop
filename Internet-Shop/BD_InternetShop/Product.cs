using System;
using System.Collections.Generic;

namespace Internet_Shop;

public partial class Product
{
    public int Id { get; set; }

    public string Brand { get; set; } = null!;

    public string Model { get; set; } = null!;

    public int IdCategory { get; set; }

    public string? Description { get; set; }

    public int Price { get; set; }

    public string Image { get; set; }
}
