using System;
using System.Collections.Generic;

namespace Gest_Hotel.Models;

public partial class Client
{
    public int Id { get; set; }

    public string? Nom { get; set; }

    public string? Prenom { get; set; }

    public string? Email { get; set; }

    public string? MotDePasse { get; set; }

    public int? PointsFidelite { get; set; }

    public int? OffreFideliteId { get; set; }

    public virtual OffreFidelite? OffreFidelite { get; set; }

    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
