using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace dyads.DbModels;

public partial class EdificioContext : DbContext
{
    public EdificioContext()
    {
    }

    public EdificioContext(DbContextOptions<EdificioContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Locker> Lockers { get; set; }

    public virtual DbSet<Repartidore> Repartidores { get; set; }

    public virtual DbSet<Residente> Residentes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=EdificioLockers;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Locker>(entity =>
        {
            entity.HasKey(e => e.LockerId).HasName("PK__lockers__5747040B597309A3");

            entity.ToTable("lockers");

            entity.Property(e => e.LockerId)
                .ValueGeneratedNever()
                .HasColumnName("lockerId");
            entity.Property(e => e.CodigoActual)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("codigo_actual");
            entity.Property(e => e.Estado)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("estado");
            entity.Property(e => e.FechaDeposito)
                .HasColumnType("datetime")
                .HasColumnName("fecha_deposito");
            entity.Property(e => e.RepartidorId).HasColumnName("repartidorId");
            entity.Property(e => e.ResidenteId).HasColumnName("residenteId");
            entity.Property(e => e.Tamano)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("tamano");
            entity.Property(e => e.TrackingPaquete)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("tracking_paquete");
            entity.Property(e => e.Ubicacion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ubicacion");
            entity.Property(e => e.UltimaMantencion).HasColumnName("ultima_mantencion");

            entity.HasOne(d => d.Repartidor).WithMany(p => p.Lockers)
                .HasForeignKey(d => d.RepartidorId)
                .HasConstraintName("FK__lockers__reparti__3C69FB99");

            entity.HasOne(d => d.Residente).WithMany(p => p.Lockers)
                .HasForeignKey(d => d.ResidenteId)
                .HasConstraintName("FK__lockers__residen__3B75D760");
        });

        modelBuilder.Entity<Repartidore>(entity =>
        {
            entity.HasKey(e => e.RepartidorId).HasName("PK__repartid__4D1DF5E395AEA830");

            entity.ToTable("repartidores");

            entity.Property(e => e.RepartidorId)
                .ValueGeneratedNever()
                .HasColumnName("repartidorId");
            entity.Property(e => e.Apellido)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("apellido");
            entity.Property(e => e.CredencialValida).HasColumnName("credencial_valida");
            entity.Property(e => e.Empresa)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("empresa");
            entity.Property(e => e.LegajoNumero)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("legajo_numero");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Telefono)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("telefono");
        });

        modelBuilder.Entity<Residente>(entity =>
        {
            entity.HasKey(e => e.ResidenteId).HasName("PK__resident__A733F702014858E7");

            entity.ToTable("residentes");

            entity.Property(e => e.ResidenteId)
                .ValueGeneratedNever()
                .HasColumnName("residenteId");
            entity.Property(e => e.Apellido)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("apellido");
            entity.Property(e => e.Departamento)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("departamento");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.PrefNotif)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("pref_notif");
            entity.Property(e => e.Telefono)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("telefono");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
