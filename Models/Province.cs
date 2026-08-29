using System.ComponentModel.DataAnnotations;

namespace PropertyBusiness.Models
{
    public class Province
    {
        public int Id { get; set; }
        [Required, MaxLength(250)]
        public required string Title { get; set; }
        public ICollection<Office> Offices { get; set; } = new List<Office>();
        public ICollection<PersonProvince> ServiceAreas { get; set; } = new List<PersonProvince>();
        
    }
}