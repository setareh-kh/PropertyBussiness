using System.ComponentModel.DataAnnotations;

namespace PropertyBusiness.Models;

public class Area
{
    public int Id { get; set; }

    [Required, MaxLength(250)]
    public required string Name { get; set; }

    public ICollection<Person> Persons { get; set; } = new List<Person>();
}