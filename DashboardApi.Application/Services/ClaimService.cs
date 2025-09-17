using DashboardApi.Infrastructure.Interfaces;
using DashBoardApi.Application.Interfaces;
using DashBoardApi.Domain.Entities;

namespace DashBoardApi.Application.Services
{
    public class ClaimService : IClaimService
    {
        private readonly IClaimRepository _repository;

        public ClaimService(IClaimRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ClaimTransaction>> GetClaimTransactionAsync(string city, DateTime fromDate, DateTime toDate)
        {
            return await _repository.GetClaimTransactionsAsync(city, fromDate, toDate);
        }
    }
}