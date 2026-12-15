class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter your marks: ");
        int.TryParse(Console.ReadLine(), out int marks);
        
        Console.Write("Enter total marks: ");
        int.TryParse(Console.ReadLine(), out int total);
        
        // Breakpoint 1: Before calculation
        double percentage = (double)marks / total * 100;
        
        // Breakpoint 2: After calculation
        Console.WriteLine($"Percentage: {percentage}");
    }
}