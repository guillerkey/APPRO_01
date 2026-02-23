using Microsoft.EntityFrameworkCore;
using Domain.Entities;

namespace Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuario => Set<Usuario>();
    public DbSet<TipoUsuario> TipoUsuario => Set<TipoUsuario>();
    public DbSet<Membresia> Membresia => Set<Membresia>();
    public DbSet<MembresiaUsuario> MembresiaUsuario => Set<MembresiaUsuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Membresia>()
            .Property(m => m.Valor)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Usuario>()
            .HasOne(u => u.TipoUsuario)
            .WithMany(t => t.Usuarios)
            .HasForeignKey(u => u.TipoUsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MembresiaUsuario>()
            .HasOne(mu => mu.Usuario)
            .WithMany(u => u.MembresiaUsuario)
            .HasForeignKey(mu => mu.UsuarioId);

        modelBuilder.Entity<MembresiaUsuario>()
            .HasOne(mu => mu.Membresia)
            .WithMany(m => m.MembresiaUsuario)
            .HasForeignKey(mu => mu.MembresiaId);

        // =============================
        // INDICES
        // =============================

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.TipoUsuarioId);

        modelBuilder.Entity<MembresiaUsuario>()
            .HasIndex(mu => mu.UsuarioId);

        modelBuilder.Entity<MembresiaUsuario>()
            .HasIndex(mu => mu.MembresiaId);

        modelBuilder.Entity<TipoUsuario>()
            .HasIndex(t => t.Tipo)
            .IsUnique();

    }

}
