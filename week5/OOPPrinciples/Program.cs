
namespace OOPPrinciples
{
    //using AbstractionDemo;
    using VehicleDemo;

    class Program
    {
        static void Main()
        {
            // Task 1 - Encapsulation

            BankAccount account = new BankAccount("ACC-1001", 500);

            Console.WriteLine($"Account: {account.AccountNumber}, Balance: {account.Balance:C}");

            account.Deposit(250);
            account.Withdraw(100);
            account.Withdraw(1000);
            account.Deposit(-50);

            Console.WriteLine($"Final balance: {account.Balance:C}");


// Task 2 - Inheritance

VehicleDemo.Car car = new VehicleDemo.Car();

car.Brand = "Toyota";
car.Speed = 180;
car.Seats = 5;

VehicleDemo.Motorcycle motorcycle = new VehicleDemo.Motorcycle();

motorcycle.Brand = "Yamaha";
motorcycle.Speed = 220;
motorcycle.HasFairing = true;

// Car methods
car.Start();
car.DisplayInfo();
car.Stop();

Console.WriteLine();

// Motorcycle methods
motorcycle.Start();
motorcycle.DisplayInfo();
motorcycle.Stop();

Console.WriteLine();


// Task 3a - Polymorphism (Printer)

Printer printer = new Printer();

printer.Print("Hello from Print(string)");

printer.Print(42);

printer.Print("Repeat me", 3);

Console.WriteLine();

// ---- Task 3b ----
NepaliTeacher nepali = new NepaliTeacher();
nepali.Name = "Hari";
nepali.Teaching();
nepali.SalaryInfo();

EnglishTeacher english = new EnglishTeacher();
english.Name = "Emma";
english.Teaching();       // inherited — not overridden
english.SalaryInfo();
Console.WriteLine();


// ---- Task 4 ----
AbstractionDemo.Car abstractCar = new AbstractionDemo.Car();
AbstractionDemo.Bike abstractBike = new AbstractionDemo.Bike();

abstractCar.Display();
abstractCar.StartEngine();
abstractCar.StopEngine();

Console.WriteLine();

abstractBike.Display();
abstractBike.StartEngine();
abstractBike.StopEngine();

Console.WriteLine();

// ---- Task 5 ----

ElectronicsStore store = new ElectronicsStore();

Laptop laptop = new Laptop("Dell", 999.99);
Smartphone phone = new Smartphone("Samsung", 699.50);

// Add devices
store.AddDevice(laptop);
store.AddDevice(phone);

// Display all devices
store.ShowAllDeviceDetails();

// Remove smartphone
store.RemoveDevice(phone);

// Display remaining devices
store.ShowAllDeviceDetails();

        }
    }
}
