using Dapper;
using EventPlanner.Contracts.ResponseContracts;
using EventPlanner.Persistence.Model;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventPlanner.Rapport
{
    public class RapportRepository : IRapportRepository
    {
        public readonly string _connectionString;
        public RapportRepository()
        {
            _connectionString = "server=127.0.0.1;port=3306;database=eventplanner;user=root;password=root";
        }

        public async Task<List<RapportRecord>> GetRapport()
        {
            var query = @"Select e.Id As EvenementId, e.Naam As EvenementNaam, 
                            l.Id As LocatieId, l.Naam As LocatieNaam,
                            Sum(t.Status = 2)/ NullIf(Count(t.Id), 0) * 100 As PercentageTakenVoldaan,
                            Sum(t.Belangrijk = 0 And t.Status = 0) As AantalMustTakenInTodo
                                From Evenementen e join locaties l on e.LocatieId = l.Id 
                                left join taken t on e.Id = t.EvenementId 
                                    group by e.Id, e.Naam, l.Id, l.Naam";
            var connection = new MySqlConnection(_connectionString);
            var result = await connection.QueryAsync<RapportRecord>(query);
            return result.ToList();
        }
    }
}
