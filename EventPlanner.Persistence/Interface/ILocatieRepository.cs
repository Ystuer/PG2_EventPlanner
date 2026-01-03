using EventPlanner.Contracts.RequestContracts;
using EventPlanner.Contracts.ResponseContracts;
using EventPlanner.Persistence.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventPlanner.Persistence.Interface
{
    public interface ILocatieRepository
    {
        Task<LocatieResponseContract> CreateLocatie(LocatieRequestContract contract);
        Task DeleteLocatie(int id);
        Task<LocatieResponseContract> GetLocatieById(int id);
        Task<IEnumerable<LocatieResponseContract>> GetLocaties();
        Task<LocatieResponseContract> UpdateLocatie(LocatieRequestContract contract, int id);
    }
}
