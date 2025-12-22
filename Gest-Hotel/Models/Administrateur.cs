using System;
using System.Collections.Generic;

namespace Gest_Hotel.Models;

public partial class Administrateur
{
    public int Id { get; set; }

    public string? Nom { get; set; }

    public string? Prenom { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<Chambre> Chambres { get; set; } = new List<Chambre>();

    public virtual ICollection<OffreFidelite> OffreFidelites { get; set; } = new List<OffreFidelite>();

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}
