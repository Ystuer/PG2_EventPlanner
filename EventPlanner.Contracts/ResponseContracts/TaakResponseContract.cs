using EventPlanner.Persistence.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventPlanner.Contracts.ResponseContracts
{
    public class TaakResponseContract
    {
        public int Id { get; set; }
        public EvenementResponseContract Evenement { get; set; }
        public string Naam { get; set; }
        public string Beschrijving { get; set; }
        public Belangrijk Belangrijk { get; set; }
        public Status Status { get; set; }
        public DateTime DeadLineDatum { get; set; }
    }
}
