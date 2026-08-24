namespace PropertyBusiness.Models
{
    public class Organization:Account
    {
        public int Id {get; set;}
        public required string Name {get; set;}
        public required string YearFounded {get; set;}
        public required string Description {get; set;}
        public required string PhoneNumber {get; set;}
        public required string Province {get; set;}
        public required string City {get; set;}
        public required string StreetAddress {get; set;} 
        public required string PostalCode {get; set;}
        public required DateTime CreateAt {get; set;}
      
    }
}