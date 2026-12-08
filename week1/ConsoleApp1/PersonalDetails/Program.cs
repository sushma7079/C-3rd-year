namespace PersonalDetails
{
    class Program
    {
        public static void Main(string[] args)
        {
            // TODO 1: declare one variable per detail.
            //         Text uses string, a whole number uses int.
            //         The first one is done for you.
            string name = "Sushma Karki";
            int age = 22;
            string address = "Pokhara";
            long contactNumber = 9826140641;
            string email = "sushma.karki@example.com";
            string college = "London Metropolitan University";
            string course = "Computer Science";
            int yearOfStudy = 2;


            // TODO 2: declare a variable for the address, contact number,
            //         email, college, course, and year of study.

            // TODO 3: print a heading line, then one labelled line per detail.
            //         The first two are done for you as a model.
            Console.WriteLine("========== Personal Details ==========");
            Console.WriteLine($"Name          : {name}");
            Console.WriteLine($"Age           : {age}");
            Console.WriteLine($"Address       : {address}");
            Console.WriteLine($"Contact Number: {contactNumber}");
            Console.WriteLine($"Email         : {email}");
            Console.WriteLine($"College       : {college}");
            Console.WriteLine($"Course        : {course}");
            Console.WriteLine($"Year of Study : {yearOfStudy}");

            // TODO 4: print a line for every remaining detail.

            MotivationalQuote quote = new MotivationalQuote("Believe in yourself and all that you are. Know that there is something inside you that is greater than any obstacle.");
            quote.PrintQuote();
        }
    }
}