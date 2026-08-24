using System.ComponentModel.DataAnnotations;

namespace PropertyBusiness.Models
{
    public class LogoImage
    {
        public int Id { get; set; }
        [Required, MaxLength(250)]
        public required string Name { get; set; }
        [Required, MaxLength(50)]
        public required string ItemType { get; set; }
        [Required]
        public required int ItemId { get; set; }
        [Required, MaxLength(400)]
        public required string Url { get; set; }
    }
}    