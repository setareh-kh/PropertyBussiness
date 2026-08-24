using System.ComponentModel.DataAnnotations;

namespace PropertyBusiness.Models;

public class Organization : Account
{
    [Required, MaxLength(250)]
    public required string Name { get; set; }

    [Required, MaxLength(4)]
    public int YearFounded { get; set; }

    [Required, MaxLength(500)]
    public required string Description { get; set; }

    [Required, MaxLength(250)]
    public required string PhoneNumber { get; set; }

    [Required, MaxLength(250)]
    public required string Province { get; set; }

    [Required, MaxLength(250)]
    public required string City { get; set; }

    [Required, MaxLength(250)]
    public required string StreetAddress { get; set; }

    [Required, MaxLength(250)]
    public required string PostalCode { get; set; }

    public DateTime CreatedAt { get; set; }= DateTime.UtcNow;

    public ICollection<Person> Persons { get; set; } = new List<Person>();
}