using System.ComponentModel.DataAnnotations;

namespace PropertyBusiness.Models;

public class Language
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public required string Name { get; set; }

    public ICollection<Person> Persons { get; set; } = new List<Person>();
}