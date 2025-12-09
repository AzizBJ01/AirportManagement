using AM.APPCORE.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.APPCORE.Interface
{
    public interface IFlightMethod
    {
        public IList<DateTime> GetFlightDates(string destination);
        public void showFlightDetails(Plane plane);
    }
}
