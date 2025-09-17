using DashBoardApi.Domain.Entities;
using DashboardApi.Infrastructure.Interfaces;
using DashBoardWebApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DashboardApi.Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _context;

        public CustomerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> GetCustomersAsync(string city, DateTime fromDate, DateTime toDate)
        {
            return await _context.Customers
                .Where(c => c.City == city && c.CreatedAt >= fromDate && c.CreatedAt <= toDate)
                .ToListAsync();
        }
    }
}