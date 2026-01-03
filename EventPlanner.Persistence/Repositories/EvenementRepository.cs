using EventPlanner.Audit;
using EventPlanner.Contracts.RequestContracts;
using EventPlanner.Contracts.ResponseContracts;
using EventPlanner.Persistence.Interface;
using EventPlanner.Persistence.Mappers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventPlanner.Persistence.Repositories
{
    public class EvenementRepository(EventPlannerDbContext _dbContext, IAuditRepository audit) : IEvenementRepository
    {
        public async Task<EvenementResponseContract> CreateEvenement(EvenementRequestContract contract)
        {
            var createdEvenement = contract.ToEntity();
            await _dbContext.Evenementen.AddAsync(createdEvenement);
            await _dbContext.SaveChangesAsync();
            await audit.LogCreateAsync("Evenement", createdEvenement.Id, createdEvenement);
            return await GetEvenement(createdEvenement.Id);
        }

        public async Task DeleteEvenement(int id)
        {
            var foundEvenement = await _dbContext.Evenementen.FindAsync(id);
            if (foundEvenement == null) throw new Exception();
            _dbContext.Evenementen.Remove(foundEvenement);
            await _dbContext.SaveChangesAsync();
            await audit.LogDeleteAsync("Evenement", id, foundEvenement);
        }

        public async Task<EvenementResponseContract> GetEvenement(int id)
        {
            var foundEvenement = await _dbContext.Evenementen
                .Include(e => e.Locatie)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (foundEvenement == null) throw new Exception();
            await audit.LogReadAsync("Evenement", id, foundEvenement);
            return foundEvenement.ToContract();
        }

        public async Task<IEnumerable<EvenementResponseContract>> GetEvenementen()
        {
            var foundEvementen = await _dbContext.Evenementen
                .Include(e => e.Locatie)
                .ToListAsync();
            return foundEvementen.Select(e => e.ToContract());
        }

        public async Task<EvenementResponseContract> UpdateEvenement(EvenementRequestContract contract, int id)
        {
            var foundEvenement = await _dbContext.Evenementen.FindAsync(id);
            if (foundEvenement == null) throw new Exception();
            foundEvenement.Naam = contract.Naam;
            foundEvenement.LocatieId = contract.LocatieId;
            foundEvenement.StartDatum = contract.StartDatum;
            foundEvenement.EindDatum = contract.EindDatum;
            await _dbContext.SaveChangesAsync();
            await audit.LogUpdateAsync("Evenement", id, (object)contract, (object)foundEvenement);

            return await GetEvenement(foundEvenement.Id);
        }
    }
}
