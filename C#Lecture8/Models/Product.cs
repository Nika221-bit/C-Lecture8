namespace C_Lecture8.Models;

internal class Product
{


    public string Name { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public Product(string name, string description, string category, decimal price, int quantity)
    {
        Name = name;
        Description = description;
        Category = category;
        Price = price;
        Quantity = quantity;
    }

    public void PrintProduct()
    {
        Console.WriteLine($"{Name} {Description}");
        Console.WriteLine($"{Category} {Price}");
        Console.WriteLine($"{Quantity}");
    }

    public static Product CreateProduct()
    {
        Console.WriteLine("sheiwyvanet saxeli:");
        string name = Console.ReadLine();
        Console.WriteLine("sheiyvanet agwera:");
        string description = Console.ReadLine();
        Console.WriteLine("sheiyvanet kategoria:");
        string category = Console.ReadLine();
        Console.WriteLine("sheiyvanet fasi:");
        decimal price = decimal.Parse(Console.ReadLine());
        Console.WriteLine("sheiyvanet raodenoba:");
        int quantity = int.Parse(Console.ReadLine());

        Product product = new Product(name, description, category, price, quantity);
        return product;
    }

}
