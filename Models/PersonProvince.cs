using System.ComponentModel.DataAnnotations;

namespace PropertyBusiness.Models
{
    public class PersonProvince
    {
        public int PersonId { get; set; }
        public int ProvinceId { get; set; }
        public Person? Person { get; set; }
        public Province? Province { get; set; }

        
    }
}