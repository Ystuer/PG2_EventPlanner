using EventPlanner.Contracts.RequestContracts;
using EventPlanner.Contracts.ResponseContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventPlanner.Persistence.Interface
{
    public interface IEvenementRepository
    {
        Task<EvenementResponseContract> CreateEvenement(EvenementRequestContract contract);
        Task DeleteEvenement(int id);
        Task<EvenementResponseContract> GetEvenement(int id);
        Task<IEnumerable<EvenementResponseContract>> GetEvenementen();
        Task<EvenementResponseContract> UpdateEvenement(EvenementRequestContract contract, int id);
    }
}
