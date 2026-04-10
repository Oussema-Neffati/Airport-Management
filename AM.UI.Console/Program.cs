using AM.ApplicationCore.Domain;

Console.WriteLine("Hello, World!");

Plane plane = new Plane
{
    Capacity = 200,
    ManuFactureDate = new DateTime(2010, 5, 1),
    PlaneId = 1,
    PlaneType = PlaneType.Boeing
};
Console.WriteLine(plane);

/*Plane plane2 = new Plane(PlaneType.Airbus, 300, new DateTime(2015, 10, 1));
Console.WriteLine(plane2);*/

Passenger passenger = new Passenger
{
    FirstName = "oussema",
    LastName = "neffati",
    EmailAddress = "oussema.neffati@esprit.tn",
};

Console.WriteLine("---Afficher passenger---");
Console.WriteLine(passenger);
Console.WriteLine("---Tester la methode CheckProfile sans mail : ---");
Console.WriteLine(passenger.checkProfile("oussema", "neffati"));
Console.WriteLine("---Tester la methode CheckProfile avec email : ---");
Console.WriteLine(passenger.checkProfile("oussema", "neffati","oussema.neffati@esprit.tn"));

Staff staff = new Staff
{

};

Traveller traveller = new Traveller
{

};

Console.WriteLine("---Tester la methode PassengerType avec passenger---");
Console.WriteLine(passenger.Passengertype);
Console.WriteLine("---Tester la methode PassengerType avec traveller---");
Console.WriteLine(traveller.Passengertype);
Console.WriteLine("---Tester la methode PassengerType avec staff---");
Console.WriteLine(staff.Passengertype);