
using GestordePasantiasEmpresariales.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestordePasantiasEmpresariales.Infrastructure.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        public DbSet<Internship> Internships { get; set; }

        public DbSet<Supervisor> Supervisors { get; set; }

        public DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");

                entity.HasKey(u => u.UserId);

                entity.Property(u => u.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.HasIndex(u => u.Email)
                    .IsUnique();

                entity.Property(u => u.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(u => u.Role)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(u => u.CreatedAt)
                    .IsRequired();

                entity.Property(u => u.IsActive)
                    .IsRequired();
            });

            base.OnModelCreating(modelBuilder);

            // Configuración de Students
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.StudentId);

                entity.Property(s => s.Name)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(s => s.Lastname)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(s => s.Email)
                    .HasMaxLength(150)
                    .IsRequired(false);

                entity.Property(s => s.PhoneNumber)
                    .HasMaxLength(20)
                    .IsRequired(false);

                entity.Property(s => s.Address)
                    .HasMaxLength(200)
                    .IsRequired(false);
            });

            // Configuración de Internships
            modelBuilder.Entity<Internship>(entity =>
            {
                entity.HasKey(i => i.InternshipId);

                entity.Property(i => i.Title)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(i => i.Description)
                    .HasMaxLength(500)
                    .IsRequired(false);

                entity.HasOne(i => i.Student)
                    .WithMany(s => s.Internships)
                    .HasForeignKey(i => i.StudentId);
            });

            // Configuración de Supervisors
            modelBuilder.Entity<Supervisor>(entity =>
            {
                entity.HasKey(s => s.SupervisorId);

                entity.Property(s => s.Name)
                    .IsRequired();

                entity.Property(s => s.Lastname)
                    .IsRequired();

                entity.Property(s => s.Email)
                    .IsRequired();

                entity.Property(s => s.PhoneNumber)
                    .IsRequired();

                entity.Property(s => s.Position)
                    .IsRequired();
            });
        }
    }
}

