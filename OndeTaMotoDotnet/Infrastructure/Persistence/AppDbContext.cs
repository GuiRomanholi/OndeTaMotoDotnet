using Microsoft.EntityFrameworkCore;
using OndeTaMotoDotnet.Domain.Entities;

namespace OndeTaMotoDotnet.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Moto> Motos => Set<Moto>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Usuario>(cfg =>
        {
            cfg.ToTable("USUARIOS");
            cfg.HasKey(x => x.Id);
            cfg.Property(x => x.Nome).HasMaxLength(200).IsRequired();

            // Value Object Cpf como owned
            cfg.OwnsOne(x => x.Cpf, cpf =>
            {
                cpf.Property(p => p.Value)
                    .HasColumnName("CPF")
                    .HasMaxLength(11)
                    .IsRequired();
                cpf.HasIndex(p => p.Value).IsUnique();
            });

            cfg.HasMany(typeof(Moto), "_motos")
                .WithOne()
                .HasForeignKey(nameof(Moto.UsuarioId))
                .OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Moto>(cfg =>
        {
            cfg.ToTable("MOTOS");
            cfg.HasKey(x => x.Id);
            cfg.Property(x => x.Modelo).HasMaxLength(120).IsRequired();
            cfg.Property(x => x.Ano).IsRequired();

            // Value Object Placa como owned
            cfg.OwnsOne(x => x.Placa, placa =>
            {
                placa.Property(p => p.Value)
                    .HasColumnName("PLACA")
                    .HasMaxLength(8)
                    .IsRequired();
                placa.HasIndex(p => p.Value).IsUnique();
            });

            cfg.Property(x => x.UsuarioId).IsRequired();
        });
    }
}