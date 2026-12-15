class ParameterDemo
{
    public void Increase(ref int number)
    {
        number = number + 10;
    }
    
    public void GetFullName(out string fullname)
    {
        fullname = "Sadikshya Karki";
    }
    
    public int SumAll(params int[] numbers)
    {
        int sum = 0;

        foreach (int num in numbers)
        {
            sum = sum + num;
        }

        return sum;
    }
}

class Program
{
    static void Main(string[] args)
    {
        ParameterDemo obj = new ParameterDemo();
        
        // Calling Increase() using ref
        int number = 50;
        obj.Increase(ref number);
        Console.WriteLine($"Increased Number: {number}");

        // Calling GetFullName() using out
        string fullname;
        obj.GetFullName(out fullname);
        Console.WriteLine($"Full Name: {fullname}");
        
        // Calling SumAll() using params
        int total = obj.SumAll(70, 90, 40, 30, 60);
        Console.WriteLine($"Sum of All Numbers: {total}");
    }
}

