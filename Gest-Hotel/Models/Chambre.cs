using System;
using System.Collections.Generic;

namespace Gest_Hotel.Models;

public partial class Chambre
{
    public int Numero { get; set; }

    public string? TypeChambre { get; set; }

    public int? Capacite { get; set; }

    public string? Image { get; set; }

    public string? Description { get; set; }

    public double? Prix { get; set; }

    public string? Etat { get; set; }

    public int? AdministrateurId { get; set; }

    public virtual Administrateur? Administrateur { get; set; }

    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
