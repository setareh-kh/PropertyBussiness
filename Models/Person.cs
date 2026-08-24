using System.ComponentModel.DataAnnotations;

namespace PropertyBusiness.Models;

public enum PersonType
{
    Realtor,
    PropertyManager
}

public class Person : Account
{
    [Required, MaxLength(250)]
    public required string FullName { get; set; }

    [MaxLength(1000)]
    public string? Bio { get; set; }

    [Required, MaxLength(250)]
    public required string PhoneNumber { get; set; }

    [Required, MaxLength(250)]
    public required string Email { get; set; }

    [Required]
    public required DateOnly BirthDay { get; set; }

    [Required, MaxLength(250)]
    public required string LicenseNumber { get; set; }

    public ICollection<Language> Languages { get; set; } = new List<Language>();

    public ICollection<PropertyType> PropertyTypes { get; set; } = new List<PropertyType>();

    public ICollection<Area> AreasServed { get; set; } = new List<Area>();

    public PersonType Type { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }= DateTime.UtcNow;

    // FK
    public int? OrganizationId { get; set; }

    public Organization? Organization { get; set; }
}