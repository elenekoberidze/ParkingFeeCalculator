Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine(new string('-', 40));
Console.WriteLine("\tParking Fee Calculator");
Console.WriteLine(new string('-', 40));

Console.WriteLine("Vehicle selection:");
Console.WriteLine("1. Car");
Console.WriteLine("2. Motorcycle");
Console.WriteLine("3. Bus");
Console.WriteLine("4. Truck");
Console.Write("Please select a vehicle type (1-4): ");

int vehicleType = Convert.ToInt32(Console.ReadLine());
Console.ForegroundColor = ConsoleColor.Green;

switch (vehicleType)
{
    case 1:
        Console.WriteLine("You have selected Car.");
        break;
    case 2:
        Console.WriteLine("You have selected Motorcycle.");
        break;
    case 3:
        Console.WriteLine("You have selected Bus.");
        break;
    case 4:
        Console.WriteLine("You have selected Truck.");
        break;
    default:
        Console.WriteLine("Invalid vehicle type selected.");
        break;
}
Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine(new string('-', 40));
Console.Write("Please enter a weekday (1-7):");

int weekday = Convert.ToInt32(Console.ReadLine());
Console.ForegroundColor = ConsoleColor.Green;
switch (weekday)
{
    case 1:
        Console.WriteLine("You have selected Monday.");
        break;
    case 2:
        Console.WriteLine("You have selected Tuesday.");
        break;
    case 3:
        Console.WriteLine("You have selected Wednesday.");
        break;
    case 4:
        Console.WriteLine("You have selected Thursday.");
        break;
    case 5:
        Console.WriteLine("You have selected Friday.");
        break;
    case 6:
        Console.WriteLine("You have selected Saturday.");
        break;
    case 7:
        Console.WriteLine("You have selected Sunday.");
        break;
    default:
        Console.WriteLine("Invalid weekday selected.");
        break;
}

//Console.ForegroundColor = ConsoleColor.White;
//Console.WriteLine("Please enter the number of minutes parked:");

//int minutesParked = Convert.ToInt32(Console.ReadLine());
//Console.ForegroundColor = ConsoleColor.Green;
//switch(minutesParked)
//{
//    case <= 15:
//        Console.WriteLine("Parking fee is $0.00");
//        break;
//    case <= 60:
//        Console.WriteLine("Parking fee is $2.00");
//        break;
//    case <= 120:
//        Console.WriteLine("Parking fee is $4.00");
//        break;
//    default:
//        Console.WriteLine("Parking fee is Invalid");
//        break;
//}