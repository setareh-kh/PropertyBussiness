using System.ComponentModel.DataAnnotations;
using PropertyBusiness.Models;

namespace PropertyBusiness.Dtos
{

    public class UpdateOfficeDto
    {
    
        [Required, MaxLength(250)]
        public required string OfficeName { get; set; }

        [Required, MaxLength(4)]
        public int YearFounded { get; set; }

        [Required, MaxLength(500)]
        public required string Description { get; set; }

        [Required, MaxLength(250)]
        public required string City { get; set; }

        [Required, MaxLength(250)]
        public required string StreetAddress { get; set; }

        [Required, MaxLength(250)]
        public required string PostalCode { get; set; }

    }
}