using System;
using System.Collections.Generic;

namespace Gest_Hotel.Models;

public partial class SalleReunion
{
    public int Numero { get; set; }

    public string? Nom { get; set; }

    public string? Surface { get; set; }

    public int? Capacite { get; set; }

    public string? Etat { get; set; }

    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
