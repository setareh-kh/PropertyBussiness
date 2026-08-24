using Microsoft.EntityFrameworkCore;

namespace PropertyBusiness.Models;

public class MyDbContext : DbContext
{
    public MyDbContext(DbContextOptions<MyDbContext> dbContextOptions)
        : base(dbContextOptions)
    {
    }

    public DbSet<Person> Persons => Set<Person>();

    public DbSet<Organization> Organizations => Set<Organization>();

    public DbSet<LogoImage> LogoImages => Set<LogoImage>();

    public DbSet<Language> Languages => Set<Language>();

    public DbSet<PropertyType> PropertyTypes => Set<PropertyType>();

    public DbSet<Area> Areas => Set<Area>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Account inheritance
        modelBuilder.Entity<Account>()
            .HasKey(a => a.Id);

        // Person -> Organization
        modelBuilder.Entity<Person>()
            .HasOne(p => p.Organization)
            .WithMany(o => o.Persons)
            .HasForeignKey(p => p.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Person <-> Language
        modelBuilder.Entity<Person>()
            .HasMany(p => p.Languages)
            .WithMany(l => l.Persons)
            .UsingEntity(join => join.ToTable("PersonLanguages"));

        // Person <-> PropertyType
        modelBuilder.Entity<Person>()
            .HasMany(p => p.PropertyTypes)
            .WithMany(pt => pt.Persons)
            .UsingEntity(join => join.ToTable("PersonPropertyTypes"));

        // Person <-> Area
        modelBuilder.Entity<Person>()
            .HasMany(p => p.AreasServed)
            .WithMany(a => a.Persons)
            .UsingEntity(join => join.ToTable("PersonAreasServed"));

        // Language
        modelBuilder.Entity<Language>()
            .HasIndex(l => l.Name)
            .IsUnique();

        // PropertyType
        modelBuilder.Entity<PropertyType>()
            .HasIndex(pt => pt.Name)
            .IsUnique();

        // Area
        modelBuilder.Entity<Area>()
            .HasIndex(a => a.Name)
            .IsUnique();
    }
}