class Calculator
{
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome to the Calculator");
    }
    
    public int Add(int num1, int num2)
    {
        return num1 + num2;
    }
    
    public int Multiply(int num1, int num2 = 1)
    {
        return num1 * num2;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Calculator cal = new Calculator();
        
        cal.PrintWelcome();
        
        // Call Add method
        int sum = cal.Add(70, 160);
        Console.WriteLine($"Addition: {sum}");
        
        // Call Multiply method with two arguments
        int result1 = cal.Multiply(7, 9);
        Console.WriteLine($"Multiplication: {result1}");
        
        // Call Multiply method with one argument
        int result2 = cal.Multiply(8);
        Console.WriteLine($"Multiplication with default value: {result2}");
    }
}