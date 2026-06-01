using System;
using System.Collections.Generic;

namespace WpfApp9.Models;

public partial class Tovar
{
    public int Id { get; set; }

    public string Articul { get; set; } = null!;

    public int IdTovarName { get; set; }

    public string EdIzm { get; set; } = null!;

    public decimal Price { get; set; }

    public int IdSupplier { get; set; }

    public int IdCreator { get; set; }

    public int IdCategory { get; set; }

    public byte Discount { get; set; }

    public int CountInWarehouse { get; set; }

    public string Discription { get; set; } = null!;

    public int? IdPhoto { get; set; }

    public virtual Category IdCategoryNavigation { get; set; } = null!;

    public virtual Creator IdCreatorNavigation { get; set; } = null!;

    public virtual Photo? IdPhotoNavigation { get; set; }

    public virtual Supply IdSupplierNavigation { get; set; } = null!;

    public virtual TovarName IdTovarNameNavigation { get; set; } = null!;

    public virtual Order? Order { get; set; }
}
