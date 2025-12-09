// See https://aka.ms/new-console-template for more information


using AM.APPCORE.domain;
using AM.APPCORE.service;

using System.Collections.Generic;

Plane plane = new Plane();
plane.capacity = 51742000;
plane.ManufactureDate = new DateTime(2025,12,10);
plane.PlaneType = PlaneType.Boing;
Console.WriteLine(plane.ToString());
Plane p1 = new Plane(6000,2,new DateTime(2002,7,18),PlaneType.Airubus);
Console.WriteLine(p1.ToString());
//initialiseur d'objet
Plane p2 =new Plane { capacity=555000 , PlaneType= PlaneType.Airubus, ManufactureDate =new DateTime(1998,11,11) };
Console.WriteLine(p2);
Passenger pass = new Passenger { FirstName="khawla" , LastName="Dridi"  };
Console.WriteLine(pass.CheckProfile("farah","ayari"));
Passenger pass2 = new Passenger { FirstName = "Islem", LastName = "Azzouz" , EmailAddress="islem.azzouz@esprit.com"};
Console.WriteLine(pass2.CheckProfile("Azzouz", "Islem", "islem.azzouz@esprit.com"));
Console.WriteLine(pass2.Login("Azzouz", "Islem", "islem.aboud@esprit.com"));
Console.WriteLine(pass2.Login("Azizi", "Islem"));
//pass.PassengerType();
/*Staff s=new Staff();
s.PassengerType();*/
Traveller traveller= new Traveller();
traveller.PassengerType();
FlightMethod fm = new FlightMethod();
fm.flights = TestData.listFlights;
foreach (var item in fm.GetFlightDates("Paris"))
{
    Console.WriteLine(item);
}

Console.WriteLine("---flights to paris:----");
fm.GetFlights("Destination", "Paris");

Console.WriteLine("test showFlightDetails function :");
fm.showFlightDetails(TestData.Airbusplane);

Console.WriteLine("---TEST FUNCTION 3----");
Console.WriteLine("flights btwn x date and next 7 days:");
Console.WriteLine(fm.ProgrammedFlightNumber(new DateTime(2022, 01, 01)));



Console.WriteLine("---TEST FUNCTION 4----");
Console.WriteLine("average duration to paris:");
Console.WriteLine(fm.DurationAverage("Paris"));




Console.WriteLine("---TEST FUNCTION 5----");
Console.WriteLine("Flights ordered by duration (DESC):");
foreach (var flight in fm.OrderedDurationFlights())
{
    Console.WriteLine($"Destination: {flight.Destination} | Duration: {flight.EstimatedDuration}");
}



Console.WriteLine("---TEST FUNCTION 6----");
Console.WriteLine("Top 3 senior travellers for a test flight:");
Flight testFlight = TestData.listFlights[0]; // or any Flight you want
foreach (var nationality in fm.SeniorTravellers(testFlight))
{
    Console.WriteLine(nationality);
}


Console.WriteLine("---TEST FUNCTION 7----");
fm.DestinationGroupedFlights();  // already prints inside the method



Passenger p = new Passenger
{
    FirstName = "mohamed",
    LastName = "ali",
    EmailAddress = "lol@gmail.com"
};
PassengerExtension.UpperFullName(p);

Console.WriteLine("---TEST extension method----");
Console.WriteLine(p);

