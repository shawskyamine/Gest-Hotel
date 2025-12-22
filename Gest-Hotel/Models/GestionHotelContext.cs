using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Gest_Hotel.Models;

public partial class GestionHotelContext : DbContext
{
    public GestionHotelContext()
    {
    }

    public GestionHotelContext(DbContextOptions<GestionHotelContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Administrateur> Administrateurs { get; set; }

    public virtual DbSet<Chambre> Chambres { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<OffreFidelite> OffreFidelites { get; set; }

    public virtual DbSet<Reservation> Reservations { get; set; }

    public virtual DbSet<SalleReunion> SalleReunions { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<Tablerestaurant> Tablerestaurants { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-DIKRA\\SQLEXPRESS;Database=GestionHotel;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrateur>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Administ__3214EC075B555437");

            entity.ToTable("Administrateur");

            entity.HasIndex(e => e.Email, "UQ__Administ__A9D10534C8D371AA").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Nom).HasMaxLength(50);
            entity.Property(e => e.Prenom).HasMaxLength(50);
        });

        modelBuilder.Entity<Chambre>(entity =>
        {
            entity.HasKey(e => e.Numero).HasName("PK__Chambre__7E532BC76F059A5C");

            entity.ToTable("Chambre");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Etat).HasMaxLength(30);
            entity.Property(e => e.Image).HasMaxLength(200);
            entity.Property(e => e.TypeChambre).HasMaxLength(50);

            entity.HasOne(d => d.Administrateur).WithMany(p => p.Chambres)
                .HasForeignKey(d => d.AdministrateurId)
                .HasConstraintName("FK_Chambre_Admin");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Client__3214EC0743C9E446");

            entity.ToTable("Client");

            entity.HasIndex(e => e.Email, "UQ__Client__A9D105345E3DC874").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.MotDePasse).HasMaxLength(100);
            entity.Property(e => e.Nom).HasMaxLength(50);
            entity.Property(e => e.Prenom).HasMaxLength(50);

            entity.HasOne(d => d.OffreFidelite).WithMany(p => p.Clients)
                .HasForeignKey(d => d.OffreFideliteId)
                .HasConstraintName("FK_OffreFidelite_Client");
        });

        modelBuilder.Entity<OffreFidelite>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OffreFid__3214EC07D2A7D7B3");

            entity.ToTable("OffreFidelite");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.NomOffre).HasMaxLength(50);
            entity.Property(e => e.Photo).HasMaxLength(200);

            entity.HasOne(d => d.Administrateur).WithMany(p => p.OffreFidelites)
                .HasForeignKey(d => d.AdministrateurId)
                .HasConstraintName("FK_OffreFidelite_Admin");
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Reservat__3214EC07F830E3E7");

            entity.ToTable("Reservation");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.TypeService).HasMaxLength(50);

            entity.HasOne(d => d.ChambreNumeroNavigation).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.ChambreNumero)
                .HasConstraintName("FK_Reservation_Chambre");

            entity.HasOne(d => d.Client).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.ClientId)
                .HasConstraintName("FK_Reservation_Client");

            entity.HasOne(d => d.SalleReunionNumeroNavigation).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.SalleReunionNumero)
                .HasConstraintName("FK_Reservation_SalleReunion");

            entity.HasOne(d => d.TablerestaurantNumeroNavigation).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.TablerestaurantNumero)
                .HasConstraintName("FK_Reservation_Tablerestaurant");
        });

        modelBuilder.Entity<SalleReunion>(entity =>
        {
            entity.HasKey(e => e.Numero).HasName("PK__SalleReu__7E532BC79B529C5D");

            entity.ToTable("SalleReunion");

            entity.Property(e => e.Etat).HasMaxLength(30);
            entity.Property(e => e.Nom).HasMaxLength(50);
            entity.Property(e => e.Surface).HasMaxLength(50);
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Services__3214EC07BB28A454");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.NomService).HasMaxLength(50);
            entity.Property(e => e.Tarifs).HasMaxLength(150);

            entity.HasOne(d => d.Administrateur).WithMany(p => p.Services)
                .HasForeignKey(d => d.AdministrateurId)
                .HasConstraintName("FK_Services_Administrateur");
        });

        modelBuilder.Entity<Tablerestaurant>(entity =>
        {
            entity.HasKey(e => e.Numero).HasName("PK__tableres__7E532BC75C26D146");

            entity.ToTable("tablerestaurant");

            entity.Property(e => e.Etat).HasMaxLength(30);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
