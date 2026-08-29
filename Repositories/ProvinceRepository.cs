
using Microsoft.EntityFrameworkCore;
using PropertyBusiness.Models;

namespace PropertyBusiness.Repositories
{
    public class ProvinceRepository:IProvinceRepository
    {
        private readonly SqlContext _sqlContext;
        public ProvinceRepository(SqlContext context)
        {
            _sqlContext = context;

        }
      
        public async Task<Province> AddAsync(String title)
        {
            Province province = new Province
            {
                Title = title
            };
            await _sqlContext.Provinces.AddAsync(province);
            await _sqlContext.SaveChangesAsync();
            return province;
        }
          public async Task<List<Province>?> GetAllAsync()
        {
            var Provinces = await _sqlContext.Provinces.ToListAsync();
            return Provinces;
        }
        public async Task<Province?> GetByIdAsync(int id)
        {
            Province? province = await _sqlContext.Provinces.FindAsync(id);
            return province;
        }
        public async Task<bool> UpdateAsync(int id, string newTitle)
        {
             Province? province = await _sqlContext.Provinces.FindAsync(id);
            if (province != null)
            {
                province.Title=newTitle;
                await _sqlContext.SaveChangesAsync();
                return true;
            }
            else return false;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            Province? province = await _sqlContext.Provinces.FindAsync(id);
            if (province != null)
            {
                _sqlContext.Remove(province);
                await _sqlContext.SaveChangesAsync();
                return true;
            }
            else return false;
        }
        

    }
}