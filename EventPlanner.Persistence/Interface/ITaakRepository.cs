using EventPlanner.Contracts.RequestContracts;
using EventPlanner.Contracts.ResponseContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventPlanner.Persistence.Interface
{
    public interface ITaakRepository
    {
        Task<TaakResponseContract> CreateTaak(TaakRequestContract contract);
        Task DeleteTaak(int id);
        Task<TaakResponseContract> GetTaak(int id);
        Task<IEnumerable<TaakResponseContract>> GetTaken();
        Task<TaakResponseContract> UpdateTaak(TaakRequestContract contract, int id);
    }
}
