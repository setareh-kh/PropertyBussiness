using System.ComponentModel.DataAnnotations;

namespace PropertyBusiness.Models
{
    public class Organization:Account
    {
        public int Id {get; set;}
        [Required, MaxLength(250)]
        public required string Name {get; set;}
        [Required, MaxLength(4)]
        public required string YearFounded {get; set;}
        [Required, MaxLength(500)]
        public required string Description {get; set;}
        [Required, MaxLength(250)]
        public required string PhoneNumber {get; set;}
        [Required, MaxLength(250)]  
        public required string Province {get; set;}
        [Required, MaxLength(250)]
        public required string City {get; set;}
        [Required, MaxLength(250)]
        public required string StreetAddress {get; set;} 
        [Required, MaxLength(250)]
        public required string PostalCode {get; set;}
        [Required]
        public required DateTime CreateAt {get; set;}
      
    }
}