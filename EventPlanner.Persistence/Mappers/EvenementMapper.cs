using EventPlanner.Contracts.RequestContracts;
using EventPlanner.Contracts.ResponseContracts;
using EventPlanner.Persistence.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventPlanner.Persistence.Mappers
{
    public static class EvenementMapper
    {
        public static Evenement ToEntity(this EvenementRequestContract contract)
        {
            return new Evenement
            {
                Naam = contract.Naam,
                LocatieId = contract.LocatieId,
                StartDatum = contract.StartDatum,
                EindDatum = contract.EindDatum,
            };
        }

        public static EvenementResponseContract ToContract(this Evenement evenement)
        {
            return new EvenementResponseContract
            {
                Id = evenement.Id,
                Naam = evenement.Naam,
                Locatie = LocatieMapper.ToContract(evenement.Locatie),
                StartDatum = evenement.StartDatum,
                EindDatum = evenement.EindDatum,
            };
        }
    }
}
