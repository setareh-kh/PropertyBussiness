using System.ComponentModel.DataAnnotations;
using PropertyBusiness.Models;

namespace PropertyBusiness.Dtos
{

    public class SelectUserTypeDto
    {
        public int UserId { get; set; }
        public required UserType Type { get; set; }
    }
}