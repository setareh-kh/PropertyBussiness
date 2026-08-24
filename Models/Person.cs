using System.ComponentModel.DataAnnotations;

namespace PropertyBusiness.Models
{
    public enum PersonType
    {
        Realtor,
        PropertyManager
        
    }
    public class Person:Account
    {
        public int Id {get; set;}
        public required string FullName {get; set;}
        public string? Bio {get; set;}
        public required string PhoneNumber {get; set;}
        public required string Email {get; set;}
        public required DateOnly BirthDay {get; set;}
        public required string LicenseNumber {get; set;}
        public required List<string> Languages {get; set;}
        public required PersonType Type {get; set;}
        public required DateTime CreateAt {get; set;}
      
    }
}