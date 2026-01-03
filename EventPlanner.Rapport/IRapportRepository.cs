using EventPlanner.Contracts.ResponseContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventPlanner.Rapport
{
    public interface IRapportRepository
    {
        Task<List<RapportRecord>> GetRapport();
    }
}
