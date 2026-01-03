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
    public class TaakRepository(EventPlannerDbContext _dbContext, IAuditRepository audit) : ITaakRepository
    {
        public async Task<TaakResponseContract> CreateTaak(TaakRequestContract contract)
        {
            var createdTaak = contract.ToEntity();
            await _dbContext.Taken.AddAsync(createdTaak);
            await _dbContext.SaveChangesAsync();
            await audit.LogCreateAsync("Taak", createdTaak.Id, createdTaak);
            return await GetTaak(createdTaak.Id);
        }

        public async Task DeleteTaak(int id)
        {
            var foundTaak = await _dbContext.Taken.FindAsync(id);
            if (foundTaak == null) throw new Exception();
            _dbContext.Remove(foundTaak);
            await _dbContext.SaveChangesAsync();
            await audit.LogDeleteAsync("Taak", id, foundTaak);
        }

        public async Task<TaakResponseContract> GetTaak(int id)
        {
            var foundTaak = await _dbContext.Taken
                .Include(t => t.Evenement)
                    .ThenInclude(e => e.Locatie)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (foundTaak == null) throw new Exception();
            await audit.LogReadAsync("Taak", id, foundTaak);
            return foundTaak.ToContract();
        }

        public async Task<IEnumerable<TaakResponseContract>> GetTaken()
        {
            var foundTaken = await _dbContext.Taken
                .Include(t => t.Evenement)
                    .ThenInclude(e => e.Locatie)
                .ToListAsync();
            return foundTaken.Select(x => x.ToContract());
        }

        public async Task<TaakResponseContract> UpdateTaak(TaakRequestContract contract, int id)
        {
            var foundTaak = await _dbContext.Taken.FindAsync(id);
            if (foundTaak == null) throw new Exception();
            foundTaak.Naam = contract.Naam;
            foundTaak.EvenementId = contract.EvenementId;
            foundTaak.Belangrijk = contract.Belangrijk;
            foundTaak.Status = contract.Status;
            foundTaak.DeadLineDatum = contract.DeadLineDatum;
            await _dbContext.SaveChangesAsync();
            await audit.LogUpdateAsync("Taak", id, (object)contract, (object)foundTaak);

            return await GetTaak(foundTaak.Id);
        }
    }
}
