using System;
using System.Collections.Generic;

namespace WpfApp9.Models;

public partial class Pvz
{
    public int Id { get; set; }

    public int Index { get; set; }

    public string City { get; set; } = null!;

    public string Street { get; set; } = null!;

    public string HouseNum { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
