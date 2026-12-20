using System.Text;

Console.OutputEncoding = Encoding.UTF8;

const int minutesPerHour = 60;
const int freeMinutes = 15;
const int nightServiceMinutes = 720;

const int weekendDiscount = 50;
const int regularCustomerDiscount = 10;
const int electricCarDiscount = 15;
const int maxDiscount = 70;

const decimal nightServiceFee = 3.00m;
const decimal maxDailyFee = 20.00m;
decimal fee = 0m ;
decimal basePrice = 0m;
decimal appliedNightFee = 0m;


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

if (!int.TryParse(Console.ReadLine(), out int vehicleType))
{
    Console.WriteLine("All inputs must be integers.");
    return;
}
if (vehicleType is < 1 or > 4)
{
    Console.WriteLine("Vehicle type must be between 1 and 4.");
    return;
}
Console.ForegroundColor = ConsoleColor.Green;

string vehicleName = vehicleType switch
{
    1 => "Car",
    2 => "Motorcycle",
    3 => "Bus",
    4 => "Truck",
    _ => "Vehicle type must be between 1 and 4.",
};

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


if(!int.TryParse(Console.ReadLine(), out int weekday))
{
    Console.WriteLine("All inputs must be integers.");
    return;
}
if (weekday is < 1 or > 7)
{
    Console.WriteLine("Weekday must be between 1 and 7.");
    return;
}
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
        Console.WriteLine("Weekday must be between 1 and 7.");
        break;
}
bool isWeekend = weekday is 6 or 7;
string dayType = isWeekend ? "Weekend" : "Weekday";
Console.ForegroundColor = ConsoleColor.White;

Console.Write("Please enter the number of minutes parked(1-1440): ");

string? minutesParked = Console.ReadLine();

if (int.TryParse(minutesParked, out int number) && (number >= 1 && number <= 1440))
{
    
}
else if(int.TryParse(minutesParked, out number) && (number < 1 || number > 1440))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Parking duration must be between 1 and 1440 minutes.");
    return;
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("All inputs must be integers.");
    return;
}

Console.ForegroundColor = ConsoleColor.Green;
int hoursParked = number / minutesPerHour;
hoursParked = number % minutesPerHour > 0 ? hoursParked + 1 : hoursParked;

Console.ForegroundColor = ConsoleColor.White;
Console.Write("Are you a regular customer?(1-Yes/0-No): ");

bool customerInput = int.TryParse(Console.ReadLine(), out int isRegularCustomer);
if(!customerInput || (isRegularCustomer != 0 && isRegularCustomer != 1))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Regular customer value must be 1 or 0.");
    return;
}

Console.ForegroundColor = ConsoleColor.White;
Console.Write("Do you have an electric car?(1-Yes/0-No): ");

bool input = int.TryParse(Console.ReadLine(), out int haveElectricCar);

if (!input || (haveElectricCar != 0 && haveElectricCar != 1))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Electric vehicle value must be 1 or 0.");
    return;
}

Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine(new string('-', 40));
if (number <= freeMinutes)
{
    hoursParked = 0;
    fee = 0m;
    basePrice = fee;
}
else if (number > freeMinutes && number <= 1440)
{
    fee = hourlyCharge * hoursParked;
    basePrice = fee;
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("All inputs must be integers.");
}


if(number > nightServiceMinutes && number <= 1440)
{
    appliedNightFee = nightServiceFee;
    fee += appliedNightFee;
}

decimal totalDiscount = 0m;

if (dayType == "Weekend")
{
    totalDiscount += weekendDiscount;
}


if (isRegularCustomer == 1)
{
    totalDiscount += regularCustomerDiscount;
}


bool isBusOrTruck = vehicleType == 3 || vehicleType == 4;
if (haveElectricCar == 1 && !isBusOrTruck)
{
    totalDiscount += electricCarDiscount;
}

if (totalDiscount > maxDiscount)
{
    totalDiscount = maxDiscount;
}

if (totalDiscount > 0)
{
    fee -= fee * (totalDiscount / 100m);
}

if (fee > maxDailyFee)
{
    fee = maxDailyFee;
}

Console.WriteLine(new string('-', 40));
Console.WriteLine($"Vehicle: {vehicleName}");
Console.WriteLine($"Day Type: {dayType}");
Console.WriteLine($"Charged Hours: {hoursParked}");
Console.WriteLine($"\nBase Price: {basePrice:F2} ₾");
Console.WriteLine($"Night Service Fee: {appliedNightFee:F2} ₾");
Console.WriteLine($"Total Discount: {totalDiscount:0}%");
Console.WriteLine(new string('-', 40));
Console.WriteLine($"\tFinal price: {fee:F2} ₾.");
Console.WriteLine(new string('-', 40));
Console.WriteLine("Thank you for using the Parking Fee Calculator!");