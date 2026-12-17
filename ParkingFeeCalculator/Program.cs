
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
switch(vehicleType)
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
