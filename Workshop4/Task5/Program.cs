enum DayType
{
    Weekday,
    Weekend
}

record Book(string title, string author, double price);

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a day: ");
        string day = Console.ReadLine();

        DayType today;
        
        if (day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
            day.Equals("Saturday", StringComparison.OrdinalIgnoreCase))
        {
            today = DayType.Weekend;
        }
        else
        {
            today = DayType.Weekday;
        }

        Console.WriteLine($"It is: {today}!");
        
        // creating first Book object
        Book book1 = new Book("Five Point Someone", "Chetan Bhagat", 600);

        // creating second object using with expression
        Book book2 = book1 with
        {
            title = "400 Days",
            price = 500
        };
        
        // printing value of first object
        Console.WriteLine("\nFirst Book:");
        Console.WriteLine(book1);
        
        // deconstructing second object into three variables
        var (title, author, price) = book2;

        // printing second object
        Console.WriteLine("\nSecond Book:");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Author: {author}");
        Console.WriteLine($"Price: {price}");
    }
}