using AM.APPCORE.domain;
using AM.APPCORE.Interface;
using System;
using System.Collections.Generic;

namespace AM.APPCORE.service
{
    public class FlightMethod : IFlightMethod
    {
        public List<Flight> flights { get; set; } = new List<Flight>();

        public Action<Plane> FlightDetailsDel;
        public Func<string, double> DurationAverageDel;

        public FlightMethod()
        {
                       FlightDetailsDel = showFlightDetails;
            DurationAverageDel = DurationAverage;
        }

        public IList<DateTime> GetFlightDates(string destination)
        {
            List<DateTime> flightDates = new List<DateTime>();

            /*foreach (var flight in flights)
            {
                if (flight.Destination == destination)
                {
                    flightDates.Add(flight.FlightDate);
                }
            }*/
            /*var query = from item in flights where item.Destination == destination select item.FlightDate;
            return query.ToList();*/
            return flights.Where (f=> f.Destination == destination)
                          .Select(f => f.FlightDate)
                          .ToList();

            //return flightDates;
        }

        public void GetFlights(string filterType, string filterValue)
        {
            switch (filterType)
            {
                case "Destination":
                    foreach (var f in flights)
                    {
                        if (f.Destination.Equals(filterValue))
                            Console.WriteLine(f);
                    }
                    break;

                case "FlightDate":
                    if (DateTime.TryParse(filterValue, out DateTime flightDate))
                    {
                        foreach (var f in flights)
                        {
                            if (f.FlightDate == flightDate)
                                Console.WriteLine(f);
                        }
                    }
                    break;

                case "EffectiveArrival":
                    if (DateTime.TryParse(filterValue, out DateTime arrival))
                    {
                        foreach (var f in flights)
                        {
                            if (f.EffectiveArrival == arrival)
                                Console.WriteLine(f);
                        }
                    }
                    break;

                default:
                    Console.WriteLine("Invalid filter type.");
                    break;
            }
        }



        public void showFlightDetails(Plane plane)
        {
            //var req = from flight in flights
             //         where flight.plane == plane
              //        select new { flight.FlightDate, flight.Destination };
              var query = flights.Where(f=> f.plane == plane)
                                 .Select(e => new { e.FlightDate, e.Destination });
            foreach (var v in query)
                Console.WriteLine("Flight Date; " + v.FlightDate + " Flight destination: " + v.Destination);
        }

        //3
        public int ProgrammedFlightNumber(DateTime startDate){
            //var request = from flight in flights
                  //        where DateTime.Compare(flight.FlightDate, startDate) > 0 && (flight.FlightDate - startDate).TotalDays < 7
                    //      select flight;
            //return request.Count();
            return flights.Count(item => item.FlightDate > startDate && (item.FlightDate - startDate).TotalDays < 7);
        }


        //4
        public double DurationAverage(string destination){
           /* return (
            from flight in flights
            where flight.Destination.Equals(destination)
            select flight.EstimatedDuration
            ).Average();*/
           return flights.Where(f => f.Destination == destination)
                         .Select(f => f.EstimatedDuration)
                         .Average();
        }


        //5
        public IEnumerable<Flight> OrderedDurationFlights()
        {
            var request = from flight in flights
                          orderby flight.EstimatedDuration descending
                          select flight;
            return request;
        }

        //6
        public IEnumerable<String> SeniorTravellers(Flight f){
            var oldestTravellers = from passenger in f.passengers.OfType<Traveller>()
                                   orderby passenger.BirthDate
                                   select passenger.Nationality;
            return oldestTravellers.Take(3);
        }

        //7
        public IEnumerable<IGrouping<string, Flight>> DestinationGroupedFlights(){
            var request = from flight in flights
                          group flight by flight.Destination;
            foreach (var group in request){
                Console.WriteLine("Destination: " + group.Key);
                foreach (var f in group)
                    Console.WriteLine("Décollage: " + f.FlightDate);
            }
            return request;
        }
    }
}
