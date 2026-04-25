using System.Security.Cryptography;
using System.Text;
using System.IO; 

List<User> userDatabase = new List<User>();

while (true)
{
    Console.WriteLine("\n--- SECURE LOGIN SYSTEM ---");
    Console.WriteLine("1. Register\n2. Login\n3. Exit");
    Console.Write("Choice: ");
    string choice = Console.ReadLine();

    if (choice == "1")
    {
        Console.Write("New Username: ");
        string name = Console.ReadLine();
        Console.Write("New Password: ");
        string pass = Console.ReadLine();

        userDatabase.Add(new User
        {
            Username = name,
            Password = Security.HashPassword(pass),
            Role = "User"
        });

        Logger.Write($"New user registered: {name}");
        Console.WriteLine("Registered successfully!");
    }
    else if (choice == "2")
    {
        Console.Write("Username: ");
        string inputName = Console.ReadLine();
        Console.Write("Password: ");
        string inputPass = Console.ReadLine();

        string hashedInput = Security.HashPassword(inputPass);
        var user = userDatabase.Find(u => u.Username == inputName && u.Password == hashedInput);

        if (user != null)
        {
            Console.WriteLine($"\nSUCCESS! Welcome {user.Username}.");
            Logger.Write($"Login success: {user.Username}");
        }
        else
        {
            Console.WriteLine("\nERROR: Invalid credentials.");
            Logger.Write($"Login failed for: {inputName}");
        }
    }
    else if (choice == "3") break;
}

class User
{
    public string Username { get; set; }
    public string Password { get; set; }
    public string Role { get; set; }
}

class Security
{
    public static string HashPassword(string input)
    {
        var bytes = Encoding.UTF8.GetBytes(input);
        var hash = SHA256.HashData(bytes);
        return Convert.ToBase64String(hash);
    }
}

class Logger
{
    public static void Write(string message)
    {
        string entry = $"[{DateTime.Now}] {message}" + Environment.NewLine;
        File.AppendAllText("log.txt", entry);
    }
}