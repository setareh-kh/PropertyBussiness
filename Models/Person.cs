using System.ComponentModel.DataAnnotations;

namespace PropertyBusiness.Models
{
    public class Person
    {
        public int Id { get; set; }
        [Required, MaxLength(250)]
        public required string FullName { get; set; }

        [MaxLength(1000)]
        public string? Bio { get; set; }
        [Required]
        public required DateOnly BirthDay { get; set; }= default;

        [Required, MaxLength(250)]
        public required string LicenseNumber { get; set; }=string.Empty;
        [Required]
        public DateTime? CreatedAt { get; set; }
        [Required]
        public DateTime? UpdatedAt { get; set; }
        public ICollection<PersonProvince> ServedAreas { get; set; } = new List<PersonProvince>();

        // FKs
        public int UserId { get; set; }
        public User? User { get; set; }
        public int? OfficeId { get; set; }
        public Office? Office { get; set; }

        

    }
}