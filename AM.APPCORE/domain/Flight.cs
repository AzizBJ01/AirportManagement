using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.APPCORE.domain
{
    public class Flight

    {

        public string Departure { get; set; }

        [ForeignKey("plane")]

        public int planeFk { get; set; }
        //depends on placement
        //[ForeignKey("planeFk")]
        public Plane plane { get; set; }

        public IList <Passenger> passengers { get; set; }
        public string Destination { get; set; }
        public DateTime EffectiveArrival { get; set; }
        public DateTime FlightDate { get; set; }

        public string airline { get; set; }
        public int EstimatedDuration { get; set; }
        public int FlightId { get; set; }
        public override string ToString()
        {
            return " Flight date:" + FlightDate
                + " ,Estimated duration :" + EstimatedDuration
                + " ,Destination:" + Destination
                + " ,Departure:" + Departure
                ;
        }
    }
}
