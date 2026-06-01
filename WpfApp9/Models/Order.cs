using System;
using System.Collections.Generic;

namespace WpfApp9.Models;

public partial class Order
{
    public int IdOrder { get; set; }

    public string Articul { get; set; } = null!;

    public DateOnly OrderData { get; set; }

    public DateOnly DeliveryData { get; set; }

    public int IdPzv { get; set; }

    public int IdUser { get; set; }

    public int Code { get; set; }

    public int IdStatus { get; set; }

    public virtual Tovar IdOrderNavigation { get; set; } = null!;

    public virtual Pvz IdPzvNavigation { get; set; } = null!;

    public virtual OrderStatus IdStatusNavigation { get; set; } = null!;

    public virtual User IdUserNavigation { get; set; } = null!;
}
