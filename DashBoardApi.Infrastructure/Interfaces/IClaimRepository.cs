using DashBoardApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DashboardApi.Infrastructure.Interfaces
{
    public interface IClaimRepository
    {
        Task<IEnumerable<ClaimTransaction>> GetClaimTransactionsAsync(string city, DateTime fromDate, DateTime toDate);
    }
}
