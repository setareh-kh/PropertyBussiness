using System.ComponentModel.DataAnnotations;

namespace PropertyBusiness.Dtos
{

    public class ProfileDetailDto
    {
        [Required, MaxLength(250)]
        public required string PhoneNumber { get; set; }
        public required DateOnly BirthDay { get; set; }
    }
}