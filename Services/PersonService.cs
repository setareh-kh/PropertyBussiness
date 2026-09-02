using AutoMapper;
using MySqlX.XDevAPI.CRUD;
using PropertyBusiness.Dtos;
using PropertyBusiness.Models;
using PropertyBusiness.Repositories;

namespace PropertyBusiness.Services
{
    public class PersonService : IPersonService
    {
        private readonly IPersonRepository _personRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public PersonService(IPersonRepository personRepository, IUserRepository userRepository,IMapper mapper)
        {
            _personRepository = personRepository;
            _userRepository = userRepository;
            _mapper=mapper;
        }
        //use case:complete register
        public async Task<bool> CreatePersonAsync(CreatePersonDto dto)
        {
            var person = _mapper.Map<Person>(dto);
            var existingUser = await _userRepository.GetByIdAsync(person.UserId);
            if (existingUser == null)
                throw new Exception("please register first");
            var existingPerson= await _personRepository.GetByUserIdAsync(person.UserId);
            if (existingPerson != null)
                throw new Exception("Person is already exists");
            await _personRepository.AddAsync(person);
            return true;
        }
        public async Task<bool> CompleteDetail(ProfileDetailDto profileDetailDto)
        {
            return true;
        }



    }
}