using Microsoft.EntityFrameworkCore;

namespace PropertyBusiness.Models;

public class SqlContext : DbContext
{
    public SqlContext(DbContextOptions<SqlContext> dbContextOptions)
        : base(dbContextOptions)
    {
    }
    public DbSet<User> Users => Set<User>();
    public DbSet<Person> Persons => Set<Person>();
    public DbSet<Office> Offices => Set<Office>();
    public DbSet<Province> Provinces => Set<Province>();
    public DbSet<PersonProvince> PersonProvinces => Set<PersonProvince>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // User -> Person
        modelBuilder.Entity<User>()
            .HasMany(u => u.Persons)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        // User -> Office
        modelBuilder.Entity<User>()
            .HasMany(u => u.Offices)
            .WithOne(o => o.User)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Person -> Office
        modelBuilder.Entity<Person>()
            .HasOne(p => p.Office)
            .WithMany(o => o.Persons)
            .HasForeignKey(p => p.OfficeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Office -> Province
        modelBuilder.Entity<Office>()
            .HasOne(o => o.Province)
            .WithMany(p => p.Offices)
            .HasForeignKey(p => p.ProvinceId)
            .OnDelete(DeleteBehavior.Restrict);
        //person -> PersonProvince<-Province
        modelBuilder.Entity<PersonProvince>()
        .HasKey(pp => new
        {
            pp.PersonId,
            pp.ProvinceId
        });

        modelBuilder.Entity<PersonProvince>()
            .HasOne(pp => pp.Person)
            .WithMany(p => p.ServedAreas)
            .HasForeignKey(pp => pp.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PersonProvince>()
            .HasOne(pp => pp.Province)
            .WithMany(p => p.ServiceAreas)
            .HasForeignKey(pp => pp.ProvinceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}