using System;
using System.Collections.Generic;

namespace Gest_Hotel.Models;

public partial class Service
{
    public int Id { get; set; }

    public string? NomService { get; set; }

    public string? Description { get; set; }

    public int? AdministrateurId { get; set; }

    public string? Tarifs { get; set; }

    public virtual Administrateur? Administrateur { get; set; }
}
