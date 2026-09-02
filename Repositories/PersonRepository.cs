using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PropertyBusiness.Dtos;
using PropertyBusiness.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace PropertyBusiness.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        private readonly SqlContext _sqlContext;
        private readonly IMapper _mapper;
        public PersonRepository(SqlContext context, IMapper mapper)
        {
            _sqlContext = context;
            _mapper = mapper;
        }
        public async Task<Person> AddAsync(Person person)
        {
            person.CreatedAt = DateTime.UtcNow;
            await _sqlContext.Persons.AddAsync(person);
            await _sqlContext.SaveChangesAsync();
            return person;
        }
        public async Task<Person?> GetByIdAsync(int id)
        {
            Person? person = await _sqlContext.Persons.FindAsync(id);
            return person;
        }
        public async Task<Person?> GetByUserIdAsync(int userId)
        {
            Person? person = await _sqlContext.Persons.FirstOrDefaultAsync(p => p.UserId == userId);
            return person;
        }
        public async Task<bool> UpdateAsync(int id, UpdatePersonDto updatePersonDto)
        {
            Person? person = await _sqlContext.Persons.FindAsync(id);
            if (person != null)
            {
                _mapper.Map(updatePersonDto, person);
                person.UpdatedAt = DateTime.UtcNow;
                await _sqlContext.SaveChangesAsync();
                return true;
            }
            else return false;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            Person? person = await _sqlContext.Persons.FindAsync(id);
            if (person != null)
            {
                _sqlContext.Remove(person);
                await _sqlContext.SaveChangesAsync();
                return true;
            }
            else return false;
        }
        public async Task<List<Person>?> GetAllAsync()
        {
            var persons = await _sqlContext.Persons.ToListAsync();
            return persons;
        }
    }
}