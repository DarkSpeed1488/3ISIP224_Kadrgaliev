using System;
using System.Collections.Generic;

namespace OnlineStoreWpf;

public partial class CartItem
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public virtual Product Product { get; set; } = null!;
}
