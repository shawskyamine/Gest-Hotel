using System;
using System.Collections.Generic;

namespace Gest_Hotel.Models;

public partial class Reservation
{
    public int Id { get; set; }

    public int? NombrePersonnes { get; set; }

    public DateOnly? DateReservation { get; set; }

    public TimeOnly? HeureDebut { get; set; }

    public string? TypeService { get; set; }

    public double? PrixTotal { get; set; }

    public string? Description { get; set; }

    public TimeOnly? Duree { get; set; }

    public int? ClientId { get; set; }

    public int? ChambreNumero { get; set; }

    public int? TablerestaurantNumero { get; set; }

    public int? SalleReunionNumero { get; set; }

    public virtual Chambre? ChambreNumeroNavigation { get; set; }

    public virtual Client? Client { get; set; }

    public virtual SalleReunion? SalleReunionNumeroNavigation { get; set; }

    public virtual Tablerestaurant? TablerestaurantNumeroNavigation { get; set; }
}
