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
    public class LocatieRepository(EventPlannerDbContext dbContext, IAuditRepository audit) : ILocatieRepository
    {
        public async Task<LocatieResponseContract> CreateLocatie(LocatieRequestContract contract)
        {
            var createdLocation = contract.ToEntity();
            await dbContext.Locaties.AddAsync(createdLocation);
            await dbContext.SaveChangesAsync();
            await audit.LogCreateAsync("Locatie", (int)createdLocation.Id, createdLocation);
            return await GetLocatieById(createdLocation.Id);
        }

        public async Task DeleteLocatie(int id)
        {
            var foundLocation =  await dbContext.Locaties.FindAsync(id);
            if (foundLocation == null) throw new Exception();
            dbContext.Remove(foundLocation);
            await dbContext.SaveChangesAsync();
            await audit.LogDeleteAsync("locatie", id, foundLocation);
        }

        public async Task<LocatieResponseContract> GetLocatieById(int id)
        {
            var foundLocation = await dbContext.Locaties.FirstOrDefaultAsync(x => x.Id == id);
            await audit.LogReadAsync("Locatie", id, foundLocation);
            return foundLocation.ToContract() ?? throw new Exception();
        }

        public async Task<IEnumerable<LocatieResponseContract>> GetLocaties()
        {
            var foundLocations = await dbContext.Locaties.ToListAsync();
            return foundLocations.Select(l => l.ToContract());
        }

        public async Task<LocatieResponseContract> UpdateLocatie(LocatieRequestContract contract, int id)
        {
            var foundLocation = await dbContext.Locaties.FindAsync(id);
            if (foundLocation == null) throw new Exception();
            foundLocation.Naam = contract.Naam;
            foundLocation.Beschrijving = contract.Beschrijving;
            foundLocation.GpsLat = contract.GpsLat;
            foundLocation.GpsLon = contract.GpsLon;
            await dbContext.SaveChangesAsync();
            await audit.LogUpdateAsync("Update", (int)id, (object)contract, (object)foundLocation);
            
            return foundLocation.ToContract();
        }
    }
}
