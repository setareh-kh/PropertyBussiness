using System.ComponentModel.DataAnnotations;
using PropertyBusiness.Models;

namespace PropertyBusiness.Dtos
{

    public class VerifyEmailDto
    {
        public int UserId { get; set; }
        public required string VerifyCode { get; set; }
    }
}