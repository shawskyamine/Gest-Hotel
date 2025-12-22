using System;
using System.Collections.Generic;

namespace Gest_Hotel.Models;

public partial class OffreFidelite
{
    public int Id { get; set; }

    public string? NomOffre { get; set; }

    public string? Description { get; set; }

    public string? Photo { get; set; }

    public double? Reduction { get; set; }

    public int? AdministrateurId { get; set; }

    public virtual Administrateur? Administrateur { get; set; }

    public virtual ICollection<Client> Clients { get; set; } = new List<Client>();
}
