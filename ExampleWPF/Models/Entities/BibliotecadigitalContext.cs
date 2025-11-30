using Microsoft.EntityFrameworkCore;

namespace ExampleWPF.Models.Entities;

public partial class BibliotecadigitalContext : DbContext
{
    public BibliotecadigitalContext()
    {
    }

    public BibliotecadigitalContext(DbContextOptions<BibliotecadigitalContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Autor> Autor { get; set; }

    public virtual DbSet<Libro> Libro { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_uca1400_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Autor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("autor");

            entity.HasIndex(e => e.Nombre, "autor_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.FechaNacimiento).HasColumnType("datetime");
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<Libro>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("libro");

            entity.HasIndex(e => e.IdAutor, "libro_autor_FK");

            entity.HasIndex(e => e.Nombre, "libro_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.FechaPublicacion).HasColumnType("datetime");
            entity.Property(e => e.IdAutor).HasColumnType("int(11)");
            entity.Property(e => e.Nombre).HasMaxLength(256);

            entity.HasOne(d => d.IdAutorNavigation).WithMany(p => p.Libro)
                .HasForeignKey(d => d.IdAutor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("libro_autor_FK");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
