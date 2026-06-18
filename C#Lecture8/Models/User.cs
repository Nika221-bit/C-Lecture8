namespace C_Lecture8.Models;

internal class User
{


    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public DateOnly BirthDate { get; set; }

    public User(string firstName, string lastName, string email, string password, DateOnly birthDate)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Password = password;
        BirthDate = birthDate;
    }

    public void PrintUser()
    {
        Console.WriteLine($"{FirstName} {LastName}");
        Console.WriteLine($"{Email} {Password}");
        Console.WriteLine($"{BirthDate}");
    }

    public static User Register()
    {
        Console.WriteLine("sheiwyvanet saxeli:");
        string firstName = Console.ReadLine();
        Console.WriteLine("sheiyvanet gvari:");
        string lastname = Console.ReadLine();
        Console.WriteLine("sheiyvanet Emaili:");
        string email = Console.ReadLine();
        Console.WriteLine("sheiyvanet paroli:");
        string password = Console.ReadLine();
        Console.WriteLine("sheiyvanet dabadebis tarigi");
        DateOnly birthday = DateOnly.Parse(Console.ReadLine());

        User user = new User(firstName, lastname, email, password, birthday);

        return user;
    }
}

