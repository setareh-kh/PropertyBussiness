using System.ComponentModel.DataAnnotations;

namespace PropertyBusiness.Models
{
    public enum PersonType
    {
        Realtor,
        PropertyManager

    }
    public class Person : Account
    {
        public int Id { get; set; }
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
        [Required]
        public required List<string> Languages { get; set; }
        [Required]
        public required List<string> PropertyTypes { get; set; }
        [Required]
        public required List<string> AreasServed { get; set; }
        public required PersonType Type{ get; set; }
        [Required]
        public required DateTime CreateAt { get; set; }

    }
}