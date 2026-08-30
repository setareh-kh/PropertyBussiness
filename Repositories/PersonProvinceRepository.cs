
using Microsoft.EntityFrameworkCore;
using PropertyBusiness.Models;

namespace PropertyBusiness.Repositories
{
    public class PersonProvinceRepository:IPersonProvinceRepository
    {
        private readonly SqlContext _sqlContext;
        public PersonProvinceRepository(SqlContext context)
        {
            _sqlContext = context;
        }
        public async Task<PersonProvince> AddAsync(int personId, int provinceId)
        {
            PersonProvince pp = new PersonProvince
            {
                PersonId=personId,
                ProvinceId=provinceId
            };
            await _sqlContext.PersonProvinces.AddAsync(pp);
            await _sqlContext.SaveChangesAsync();
            return pp;
        }
          public async Task<List<PersonProvince>?> GetAllAsync()
        {
            var pp = await _sqlContext.PersonProvinces.ToListAsync();
            return pp;
        }
        public async Task<PersonProvince?> GetByIdAsync(int personId, int provinceId)
        {
            PersonProvince? pp = await _sqlContext.PersonProvinces.FindAsync(personId, provinceId);
            return pp;
        }
        public async Task<bool> UpdateAsync(int personId, int provinceId, int newPersonId, int newProvinceId)
        {
             PersonProvince? pp = await _sqlContext.PersonProvinces.FindAsync(personId, provinceId);
            if (pp != null)
            {
                pp.PersonId = newPersonId;
                pp.ProvinceId = newProvinceId;
                await _sqlContext.SaveChangesAsync();
                return true;
            }
            else return false;
        }
        public async Task<bool> DeleteAsync(int personId, int provinceId)
        {
            PersonProvince? pp = await _sqlContext.PersonProvinces.FindAsync(personId, provinceId);
            if (pp != null)
            {
                _sqlContext.Remove(pp);
                await _sqlContext.SaveChangesAsync();
                return true;
            }
            else return false;
        }
        

    }
}