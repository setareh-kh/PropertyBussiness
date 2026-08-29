using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PropertyBusiness.Dtos;
using PropertyBusiness.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace PropertyBusiness.Repositories
{
    public class OfficeRepository:IOfficeRepository
    {
        private readonly SqlContext _sqlContext;
        private readonly IMapper _mapper;
        public OfficeRepository(SqlContext context, IMapper mapper)
        {
            _sqlContext = context;
            _mapper = mapper;
        }
        public async Task<Office> AddAsync(AddOfficeDto addOfficeDto)
        {

            Office office = _mapper.Map<Office>(addOfficeDto);
            office.CreatedAt=DateTime.UtcNow;
            await _sqlContext.Offices.AddAsync(office);
            await _sqlContext.SaveChangesAsync();
            return office;
        }
        public async Task<Office?> GetByIdAsync(int id)
        {
            Office? office = await _sqlContext.Offices.FindAsync(id);
            return office;
        }

        public async Task<bool> UpdateAsync(int id, UpdateOfficeDto updateOfficeDto)
        {
            Office? office = await _sqlContext.Offices.FindAsync(id);
            if (office != null)
            {
                _mapper.Map(updateOfficeDto, office);
                office.UpdatedAt=DateTime.UtcNow;                
                await _sqlContext.SaveChangesAsync();
                return true;
            }
            else return false;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            Office? office = await _sqlContext.Offices.FindAsync(id);
            if (office != null)
            {
                _sqlContext.Remove(office);
                await _sqlContext.SaveChangesAsync();
                return true;
            }
            else return false;
        }
         public async Task<List<Office>?> GetAllAsync()
        {
            var offices = await _sqlContext.Offices.ToListAsync();
            return offices;
        }
    }
}