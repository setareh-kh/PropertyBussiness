using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PropertyBusiness.Dtos;
using PropertyBusiness.Models;
using PropertyBusiness.Services;

namespace PropertyBusiness.Controllers
{
    [ApiController]
    [Route("api/persons")]
    public class PersonController : ControllerBase
    {
        private readonly IPersonService _personService;

        public PersonController(IPersonService personService)
        {
            _personService = personService;
        }

        [HttpPost("create-person")]
        public async Task<IActionResult> CreatePerson([FromForm] CreatePersonDto dto)
        {
            var result = await _personService.CreatePersonAsync(dto);
            //if (result)
            return Ok(result);




        }
    }
}