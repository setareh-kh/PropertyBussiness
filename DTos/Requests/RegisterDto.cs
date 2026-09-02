using System.ComponentModel.DataAnnotations;
using PropertyBusiness.Models;

namespace PropertyBusiness.Dtos
{

    public class RegisterDto
    {
        [Required]
        public required string Email { get; set; }
    }
}