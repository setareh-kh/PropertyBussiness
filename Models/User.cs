using System.ComponentModel.DataAnnotations;

namespace PropertyBusiness.Models
{

    public enum UserType
    {
        Realtor,//0
        PropertyManager,//1
        Office //2
    }

    public class User
    {
        public int Id { get; set; }
        [Required, MaxLength(250)]
        public string PhoneNumber { get; set; } = "";
        [Required, MaxLength(250)]
        public required string Email { get; set; }
        public bool IsEmailVerified { get; set; }
        [Required, MaxLength(250)]
        public string? VerifyCode { get; set; }
        [Required]
        public DateTime ExpireCode { get; set; }
        public DateTime? UpdateCode { get; set; }
        public UserType? Type { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }
        public ICollection<Person> Persons { get; set; } = new List<Person>();
        public ICollection<Office> Offices { get; set; } = new List<Office>();
    }
}