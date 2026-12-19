namespace OOPPrinciples
{
    public abstract class ElectronicDevice
    {
        // Encapsulation: private fields
        private string brand = "";
        private double price;

        // Constructor
        public ElectronicDevice(string brand, double price)
        {
            this.brand = brand;
            this.price = price;
        }

        // Public properties
        public string Brand
        {
            get { return brand; }
            private set { brand = value; }
        }

        public double Price
        {
            get { return price; }
            private set { price = value; }
        }

        // Abstract method
        public abstract void ShowInfo();
    }

    // Derived class: Laptop
    public class Laptop : ElectronicDevice
    {
        public Laptop(string brand, double price)
            : base(brand, price)
        {
        }

        public void TurnOnBattery()
        {
            Console.WriteLine($"{Brand} laptop battery mode is on.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine(
                $"Laptop | Brand: {Brand} | Price: NPR{Price:F2}");
        }
    }

    // Derived class: Smartphone
    public class Smartphone : ElectronicDevice
    {
        public Smartphone(string brand, double price)
            : base(brand, price)
        {
        }

        public void EnableCamera()
        {
            Console.WriteLine($"{Brand} smartphone camera enabled.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine(
                $"Smartphone | Brand: {Brand} | Price: NPR{Price:F2}");
        }
    }

    // ElectronicsStore class
    public class ElectronicsStore
    {
        private List<ElectronicDevice> devices =
            new List<ElectronicDevice>();

        public void AddDevice(ElectronicDevice device)
        {
            devices.Add(device);
            Console.WriteLine($"Added: {device.Brand}");
        }

        public void RemoveDevice(ElectronicDevice device)
        {
            if (devices.Remove(device))
            {
                Console.WriteLine($"Removed: {device.Brand}");
            }
            else
            {
                Console.WriteLine($"Device not found: {device.Brand}");
            }
        }

        public void ShowAllDeviceDetails()
        {
            Console.WriteLine("--- All devices ---");

            foreach (ElectronicDevice device in devices)
            {
                device.ShowInfo();

                // Downcasting using pattern matching
                if (device is Laptop laptop)
                {
                    laptop.TurnOnBattery();
                }
                else if (device is Smartphone phone)
                {
                    phone.EnableCamera();
                }
            }
        }
    }
}