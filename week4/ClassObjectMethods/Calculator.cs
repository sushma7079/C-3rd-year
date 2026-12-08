
namespace ClassObjectMethods
{
    public class Calculator
    {
        // Method 1: Void Method
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        // Method 2: Int Return Type
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // Method 3: Optional Parameter
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}
