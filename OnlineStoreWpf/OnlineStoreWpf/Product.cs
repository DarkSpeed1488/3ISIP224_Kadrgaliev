using System;
using System.Collections.Generic;

namespace OnlineStoreWpf;

public partial class Product
{
    public int ProductId { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public byte[] ImageData { get; set; } = null!;

    public virtual CartItem? CartItem { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
