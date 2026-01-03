using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventPlanner.Persistence.Model
{
    public class Evenement
    {
        public int Id { get; set; }
        public int LocatieId { get; set; }
        public Locatie Locatie { get; set; }
        public string Naam { get; set; }
        public DateTime StartDatum { get; set; }
        public DateTime EindDatum { get; set; }
    }
}
