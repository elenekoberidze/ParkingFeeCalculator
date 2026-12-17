using System.Text;

Console.OutputEncoding = Encoding.UTF8;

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

int vehicleType = int.TryParse(Console.ReadLine(), out int result) ? result : 0;
Console.ForegroundColor = ConsoleColor.Green;

switch(vehicleType)
{
    case 1:
        Console.WriteLine("You have selected - Car.");
        break;
    case 2:
        Console.WriteLine("You have selected - Motorcycle.");
    break;
    case 3:
        Console.WriteLine("You have selected - Bus.");
        break;
    case 4:
        Console.WriteLine("You have selected - Truck.");
        break;
    default:
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Invalid vehicle type selected.");
        break;
}

decimal hourlyCharge = vehicleType switch
{
    1 => 2.00m,
    2 => 1.00m,
    3 => 5.00m,
    4 => 7.00m,
    _ => 0.00m
};
Console.WriteLine($"Hourly charge for selected vehicle: {hourlyCharge} ₾/hr.");

Console.ForegroundColor = ConsoleColor.White;

Console.Write("Please enter a weekday (1-7): ");

int weekday = Convert.ToInt32(Console.ReadLine());
Console.ForegroundColor = ConsoleColor.Green;

switch (weekday)
{
    case 1:
        Console.WriteLine("You have selected - Monday.");
        break;
    case 2:
        Console.WriteLine("You have selected - Tuesday.");
        break;
    case 3:
        Console.WriteLine("You have selected - Wednesday.");
        break;
    case 4:
        Console.WriteLine("You have selected - Thursday.");
        break;
    case 5:
        Console.WriteLine("You have selected - Friday.");
        break;
    case 6:
        Console.WriteLine("You have selected - Saturday.");
        break;
    case 7:
        Console.WriteLine("You have selected - Sunday.");
        break;
    default:
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Invalid weekday selected.");
        break;
}
string dayType = (weekday >= 1 && weekday <= 5) ? "Weekday" : (weekday == 6 || weekday == 7) ? "Weekend" : "Invalid";
Console.WriteLine($"Day type: {dayType}.");
Console.ForegroundColor = ConsoleColor.White;

Console.Write("Please enter the number of minutes parked(1-1440): ");

string? minutesParked = Console.ReadLine();

if (int.TryParse(minutesParked, out int number) && number >= 1 && number <= 1440)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Valid input.");
}
else if(int.TryParse(minutesParked, out number) && (number < 1 || number > 1440))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Input must be between 1 and 1440.");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("All inputs must be integers.");
}

Console.ForegroundColor = ConsoleColor.Green;
int hoursParked = number / 60;
Console.WriteLine($"You have parked for {hoursParked} hours.");

Console.ForegroundColor = ConsoleColor.White;
Console.Write("Are you a regular customer(1-Yes/0-No)?: ");
int isRegularCustomer = int.TryParse(Console.ReadLine(), out int res2) ? res2 : 0;
Console.ForegroundColor = ConsoleColor.Green;
if (isRegularCustomer == 1)
{
    Console.WriteLine("You are a regular customer.");
}
else if(isRegularCustomer == 0)
{
    Console.WriteLine("You are not a regular customer.");
}
else
{
    Console.WriteLine("Invalid input.");
}
