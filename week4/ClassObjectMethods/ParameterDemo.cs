
namespace ClassObjectMethods
{
    public class ParameterDemo
    {
        // Method 1: ref parameter
        public void Increase(ref int number)
        {
            number = number + 10;
        }

        // Method 2: out parameter
        public void GetFullName(out string fullname)
        {
            fullname = "Alex Morgan";
        }

        // Method 3: params parameter
        public int SumAll(params int[] numbers)
        {
            int sum = 0;

            foreach (int number in numbers)
            {
                sum = sum + number;
            }

            return sum;
        }
    }
}
