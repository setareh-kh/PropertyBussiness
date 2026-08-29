using System.ComponentModel.DataAnnotations;

namespace PropertyBusiness.Models
{

    public class Office
    {
        public int Id { get; set; }
        [Required, MaxLength(250)]
        public required string OfficeName { get; set; }

        [Required, MaxLength(4)]
        public int YearFounded { get; set; }

        [Required, MaxLength(500)]
        public required string Description { get; set; }

        //public required string Province { get; set; }

        [Required, MaxLength(250)]
        public required string City { get; set; }

        [Required, MaxLength(250)]
        public required string StreetAddress { get; set; }

        [Required, MaxLength(250)]
        public required string PostalCode { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [Required]
        public DateTime UpdatedAt { get; set; }

        public ICollection<Person> Persons { get; set; } = new List<Person>();
        //fk
        public int UserId { get; set; }
        public User? User { get; set; }
        public int ProvinceId  { get; set; }
        public Province? Province  { get; set; }
    
        

    }
}