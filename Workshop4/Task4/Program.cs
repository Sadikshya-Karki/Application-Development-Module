class Player
{
    public string playerName;
    public int level;
    public int health;
    
    // default constructor
    public Player()
    {
        Console.WriteLine("Default constructor has been called");
    }
    
    // parameterized constructor
    public Player(string playerName, int level, int health)
    {
        this.playerName = playerName;
        this.level = level;
        this.health = health;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // object using default constructor
        Player p1 = new Player();
        
        // assigning values
        p1.playerName = "Khushi";
        p1.level = 3;
        p1.health = 90;
        
        // object using parameterized constructor
        Player p2 = new Player("Apshana", 4, 75);
        
        // displaying first player's details
        Console.WriteLine("\nFirst Player:");
        Console.WriteLine($"Name: {p1.playerName}");
        Console.WriteLine($"Level: {p1.level}");
        Console.WriteLine($"Health: {p1.health}");

        // displaying second player's details
        Console.WriteLine("\nSecond Player:");
        Console.WriteLine($"Name: {p2.playerName}");
        Console.WriteLine($"Level: {p2.level}");
        Console.WriteLine($"Health: {p2.health}");
    }
}