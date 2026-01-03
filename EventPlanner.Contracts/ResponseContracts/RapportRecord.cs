using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventPlanner.Contracts.ResponseContracts
{
    public class RapportRecord
    {
        public int EvenementId { get; set; }
        public string EvenementNaam { get; set; }
        public int LocatieId { get; set; }
        public string LocatieNaam { get; set; }
        public double PercentageTakenVoldaan { get; set; }
        public int AantalMustTakenInTodo { get; set; }
    }
}
