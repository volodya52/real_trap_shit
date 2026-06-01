using System;
using System.Collections.Generic;

namespace WpfApp9.Models;

public partial class Supply
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
