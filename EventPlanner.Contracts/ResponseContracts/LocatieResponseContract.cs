using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventPlanner.Contracts.ResponseContracts
{
    public class LocatieResponseContract
    {
        public int Id { get; set; }
        public string Naam { get; set; }
        public string Beschrijving { get; set; }
        public int GpsLat { get; set; }
        public int GpsLon { get; set; }
    }
}
