using System.Collections.Generic;
using System.Threading.Tasks;
using CQRSDesignPattern.Model;
using Microsoft.EntityFrameworkCore;


namespace CQRSDesignPattern.Repository
{
    public class ProductRepository : IRepository<Product>
    {
        private readonly DbContext _dbContext;

        public ProductRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            return await _dbContext.Set<Product>().FindAsync(id);
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _dbContext.Set<Product>().ToListAsync();
        }

        public async Task AddAsync(Product entity)
        {
            await _dbContext.Set<Product>().AddAsync(entity);
        }

        public Task UpdateAsync(Product entity)
        {
            _dbContext.Set<Product>().Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Product entity)
        {
            _dbContext.Set<Product>().Remove(entity);
            return Task.CompletedTask;
        }

        public async Task SaveAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}
