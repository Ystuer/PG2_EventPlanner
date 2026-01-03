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
    public static class TaakMapper
    {
        public static Taak ToEntity(this TaakRequestContract contract)
        {
            return new Taak
            {
                Naam = contract.Naam,
                EvenementId = contract.EvenementId,
                Beschrijving = contract.Beschrijving,
                Belangrijk = contract.Belangrijk,
                Status = contract.Status,
                DeadLineDatum = contract.DeadLineDatum,
            };
        }

        public static TaakResponseContract ToContract(this Taak taak)
        {
            return new TaakResponseContract
            {
                Id = taak.Id,
                Naam = taak.Naam,
                Evenement = EvenementMapper.ToContract(taak.Evenement),
                Beschrijving = taak.Beschrijving,
                Belangrijk = taak.Belangrijk,
                Status = taak.Status,
                DeadLineDatum = taak.DeadLineDatum,
            };
        }
    }
}
