using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventPlanner.Contracts.ResponseContracts
{
    public class EvenementResponseContract
    {
        public int Id { get; set; }
        public LocatieResponseContract Locatie { get; set; }
        public string Naam { get; set; }
        public DateTime StartDatum { get; set; }
        public DateTime EindDatum { get; set; }
    }
}
