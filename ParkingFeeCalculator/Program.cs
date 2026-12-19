using System.Text;

Console.OutputEncoding = Encoding.UTF8;

const int minutesPerHour = 60;
const int freeMinutes = 15;
const int nightServiceMinutes = 720;

const int weekendDiscount = 50;
const int regularCustomerDiscount = 10;
const int electricCarDiscount = 15;
const int maxDiscount = 70;

const decimal nightSrviceFee = 3.00m;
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

int weekday = int.TryParse(Console.ReadLine(), out int reslt) ? reslt : 0;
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
Console.ForegroundColor = ConsoleColor.White;

Console.Write("Please enter the number of minutes parked(1-1440): ");

string? minutesParked = Console.ReadLine();

if (int.TryParse(minutesParked, out int number) && number >= 1 && number <= 1440)
{
    Console.ForegroundColor = ConsoleColor.Green;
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
int hoursParked = number / minutesPerHour;
hoursParked = number % minutesPerHour > 0 ? hoursParked + 1 : hoursParked;

Console.ForegroundColor = ConsoleColor.White;
Console.Write("Are you a regular customer(1-Yes/0-No)?: ");

bool custumerInput = int.TryParse(Console.ReadLine(), out int isRegularCustomer);
if(!custumerInput || (isRegularCustomer != 0 && isRegularCustomer != 1))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Invalid input.");
}else if(isRegularCustomer == 1)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("You are a regular customer");
}
else
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("You are not a regular customer.");
}

Console.ForegroundColor = ConsoleColor.White;
Console.Write("Do you have an electric car?(1-Yes/0-No): ");

bool input = int.TryParse(Console.ReadLine(), out int haveElectricCar);

if (!input || (haveElectricCar != 0 && haveElectricCar != 1))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Invalid input.");
}
else if (haveElectricCar == 1)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("You have an electric car");
}
else 
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Don't have an electric car");
}

if (number <= freeMinutes)
{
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
    Console.WriteLine("Invalid.");
}


if(number > nightServiceMinutes && number <= 1440)
{
    Console.ForegroundColor = ConsoleColor.Green;
    appliedNightFee = nightSrviceFee;
    fee += appliedNightFee;
    Console.WriteLine($"Night service fee applied.");
}
else
{
    Console.WriteLine("No night service fee applied.");
}

decimal totalDiscount = 0m;

if (dayType == "Weekend")
{
    totalDiscount += weekendDiscount;
}
else
{
    Console.WriteLine("No weekend discount applied.");
}

if (isRegularCustomer == 1)
{
    totalDiscount += regularCustomerDiscount;
}
else
{
    Console.WriteLine("No regular customer discount applied.");
}

bool isBusOrTruck = vehicleType == 3 || vehicleType == 4;
if (haveElectricCar == 1 && !isBusOrTruck)
{
    totalDiscount += electricCarDiscount;
}
else
{
    Console.WriteLine("No electric car discount applied.");
}

if (totalDiscount > maxDiscount)
{
    totalDiscount = maxDiscount;
    Console.WriteLine($"Total discount capped at {maxDiscount}%.");
}
else
{
    Console.WriteLine($"No total discount.");
}

if (totalDiscount > 0)
{
    fee -= fee * (totalDiscount / 100m);
}
else
{
    Console.WriteLine("No discounts applied.");
}

if (fee > maxDailyFee)
{
    fee = maxDailyFee;
    Console.WriteLine($"Maximum daily fee applied. You have to pay {fee:F2} ₾.");
}
else
{
    Console.WriteLine("No maximum daily fee applied.");
}

Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine(new string('-', 40));
Console.WriteLine($"Day Type: {dayType}");
Console.WriteLine($"Charged Hours: {hoursParked}");
Console.WriteLine($"\nBase Price: {basePrice:F2} ₾");
Console.WriteLine($"Night Service Fee: {appliedNightFee:F2} ₾");
Console.WriteLine($"Total Discount: {totalDiscount:0}%");
Console.WriteLine(new string('-', 40));
Console.WriteLine($"\tFinal parking fee: {fee:F2} ₾.");
Console.WriteLine(new string('-', 40));
Console.WriteLine("Thank you for using the Parking Fee Calculator!");