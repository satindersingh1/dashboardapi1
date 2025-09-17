using DashBoardApi.Domain.Entities;

namespace DashBoardApi.Application.Interfaces
{
    public interface IClaimService
    {
        Task<IEnumerable<ClaimTransaction>> GetClaimTransactionAsync(string city, DateTime fromDate, DateTime toDate);
    }
}
