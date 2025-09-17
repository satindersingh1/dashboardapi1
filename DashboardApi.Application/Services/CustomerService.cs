using DashboardApi.Infrastructure.Interfaces;
using DashBoardApi.Application.Interfaces;
using DashBoardApi.Domain.Entities;

namespace DashBoardApi.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Customer>> GetCustomersAsync(string city, DateTime fromDate, DateTime toDate)
        {
            return await _repository.GetCustomersAsync(city, fromDate, toDate);
        }
    }
}