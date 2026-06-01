using System;
using System.Collections.Generic;

namespace WpfApp9.Models;

public partial class TovarName
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
