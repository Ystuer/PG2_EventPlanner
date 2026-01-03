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
    public static class LocatieMapper
    {
        public static Locatie ToEntity(this LocatieRequestContract contract)
        {
            return new Locatie
            {
                Naam = contract.Naam,
                Beschrijving = contract.Beschrijving,
                GpsLat = contract.GpsLat,
                GpsLon = contract.GpsLon,
            };
        }

        public static LocatieResponseContract ToContract(this Locatie locatie)
        {
            return new LocatieResponseContract
            {
                Id = locatie.Id,
                Naam = locatie.Naam,
                Beschrijving = locatie.Beschrijving,
                GpsLat = locatie.GpsLat,
                GpsLon = locatie.GpsLon,
            };
        }
    }
}
