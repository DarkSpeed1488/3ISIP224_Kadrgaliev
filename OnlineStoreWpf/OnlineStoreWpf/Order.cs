using System;
using System.Collections.Generic;

namespace OnlineStoreWpf;

public partial class Order
{
    public int OrderId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string DeliveryAddress { get; set; } = null!;

    public DateTime OrderDate { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
