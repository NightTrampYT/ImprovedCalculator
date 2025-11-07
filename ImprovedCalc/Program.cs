namespace ImprovedCalc
{
    class Program
    {
        public static int Execute(int a, int b, string c)
        {
            int result = 0;
            switch (c)
            {
                case "+":
                    result = a + b;
                    break;
                case "-":
                    result = a - b;
                    break;
                case "*":
                    result = a * b;
                    break;
                case "/":
                    if (b != 0)
                    {
                        result = a / b;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Error: Division by zero");
                        break;
                    }
            }
            return result;
        }
        
        public static void Main()
        {
            Console.Write("Enter first number: ");
            int first = int.Parse(Console.ReadLine());
            Console.Write("Enter second number: ");
            int second = int.Parse(Console.ReadLine());
            Console.Write("Enter operation: ");
            string operation = Console.ReadLine();
            Console.Write(Execute(first, second, operation));
        }
    }
}