using System.ComponentModel.DataAnnotations;
using PropertyBusiness.Models;

namespace PropertyBusiness.Dtos
{

    public class UpdatePersonDto
    {
        [Required, MaxLength(250)]
        public required string FullName { get; set; }

        [MaxLength(1000)]
        public string? Bio { get; set; }
        [Required]
        public required DateOnly BirthDay { get; set; }

        [Required, MaxLength(250)]
        public required string LicenseNumber { get; set; }
    }
}
