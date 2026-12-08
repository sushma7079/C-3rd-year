//Console.WriteLine("Hello, World!");
namespace ClassObjectMethods
{
    class Program
    {
        static void Main()
        {
            // Add Task 1 to Task 6 here, in this order.

// ---- Task 1 ----

// Create first object
Student student1 = new Student();

student1.Name = "Amina";
student1.Age = 20;
student1.Course = "Computing";

// Create second object
Student student2 = new Student();

student2.Name = "Sushma";
student2.Age = 23;
student2.Course = "Computing";

// Access static field
Student.StudentCount = 2;

// Display student details
Console.WriteLine($"Student 1: {student1.Name}, {student1.Age}, {student1.Course}");

Console.WriteLine($"Student 2: {student2.Name}, {student2.Age}, {student2.Course}");

Console.WriteLine($"Static field Student.StudentCount: {Student.StudentCount}");

Console.WriteLine();

// ---- Task 2 ----
            Calculator calc = new Calculator();

            calc.PrintWelcome();

            int sum = calc.Add(7, 3);

            Console.WriteLine($"Add(7, 3): {sum}");
            Console.WriteLine($"Multiply(6, 4): {calc.Multiply(6, 4)}");
            Console.WriteLine($"Multiply(6): {calc.Multiply(6)}");

            Console.WriteLine();

// ---- Task 3 ----

ParameterDemo demo = new ParameterDemo();

// Example 1: ref
int score = 5;

demo.Increase(ref score);

Console.WriteLine($"Score after Increase(ref): {score}");

// Example 2: out
demo.GetFullName(out string fullName);

Console.WriteLine($"Full name from out: {fullName}");

// Example 3: params
Console.WriteLine($"SumAll(1, 2, 3, 4, 5): {demo.SumAll(1, 2, 3, 4, 5)}");

Console.WriteLine();


// ---- Task 4 ----

// Create object using default constructor
Player defaultPlayer = new Player();

// Create object using parameterized constructor
Player configuredPlayer = new Player("Amina", 3, 100);

// Display default player details
Console.WriteLine($"Default player: {defaultPlayer.PlayerName}, level {defaultPlayer.Level}, health {defaultPlayer.Health}");

// Display configured player details
Console.WriteLine($"Configured player: {configuredPlayer.PlayerName}, level {configuredPlayer.Level}, health {configuredPlayer.Health}");

Console.WriteLine();
// ---- Task 5 ----
Console.Write("Enter a day (e.g. Sunday): ");
string? dayInput = Console.ReadLine();
string day = dayInput?.Trim() ?? "";

DayType dayType =
    day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
    day.Equals("Saturday", StringComparison.OrdinalIgnoreCase)
        ? DayType.Weekend
        : DayType.Weekday;

Console.WriteLine($"It is: {dayType}");

Book firstBook = new Book("The Hobbit", "J.R.R. Tolkien", 10.99);
Book secondBook = firstBook with
{
    Title = "The Lord of the Rings",
    Price = 19.99
};

Console.WriteLine($"First book: {firstBook}");
Console.WriteLine($"Second book: {secondBook}");

(string title, string author, double price) = secondBook;
Console.WriteLine($"Deconstructed: {title} | {author} | {price}");
Console.WriteLine();


// ---- Task 6: Debugging ----

int marks = ReadNumber("Enter marks: ");
int total = ReadNumber("Enter total: ");

if (total == 0)
{
    Console.WriteLine("Total must be greater than zero.");
}
else
{
    double buggyPercentage = marks / total * 100; 
// BUG: Integer division happens first

    double correctPercentage = (double)marks / total * 100;

    Console.WriteLine($"Buggy percentage (integer division): {buggyPercentage}");
    Console.WriteLine($"Correct percentage: {correctPercentage:F2}%");

    Console.WriteLine("Breakpoints: before and after the calculation; press F10 to step.");
}

Console.WriteLine();

Console.WriteLine("Task 7 is a written research activity — see the workshop document.");

// Local function
static int ReadNumber(string prompt)
{
    while (true)
    {
        Console.Write(prompt);

        string? input = Console.ReadLine();

        if (int.TryParse(input, out int value) && value >= 0)
        {
            return value;
        }

        Console.WriteLine("Please enter a valid whole number.");
    }
}

        }
    }
}
