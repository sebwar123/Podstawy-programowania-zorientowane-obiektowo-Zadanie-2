using System;
using System.Collections.Generic;
using System.Linq;

public class Product
{
    public string Name { get; }
    public double Price { get; }

    public Product(string name, double price)
    {
        Name = name;
        Price = price;
    }
}

public class Inventory
{
    private Dictionary<Product, int> stock = new Dictionary<Product, int>();

    public void AddProduct(Product product, int quantity)
    {
        if (stock.ContainsKey(product))
            stock[product] += quantity;
        else
            stock[product] = quantity;
    }

    public void RemoveProduct(Product product, int quantity)
    {
        if (stock.ContainsKey(product) && stock[product] >= quantity)
            stock[product] -= quantity;
        else
            throw new Exception($"Brak produktu {product.Name} w magazynie.");
    }

    public bool CheckAvailability(Product product, int quantity)
    {
        return stock.ContainsKey(product) && stock[product] >= quantity;
    }
}

public class ShoppingCart
{
    private List<Product> products = new List<Product>();

    public void AddProduct(Product product)
    {
        products.Add(product);
    }

    public void RemoveProduct(Product product)
    {
        products.Remove(product);
    }

    public double CalculateTotal()
    {
        return products.Sum(p => p.Price);
    }

    public List<Product> GetProducts()
    {
        return products;
    }
}

public class Order
{
    public List<Product> Products { get; }
    public double Total { get; }
    public bool Completed { get; }

    public Order(ShoppingCart cart, Inventory inventory)
    {
        Products = new List<Product>(cart.GetProducts());
        Total = cart.CalculateTotal();

        // sprawdzanie 
        foreach (var product in Products)
        {
            if (!inventory.CheckAvailability(product, 1))
                throw new Exception($"Produkt {product.Name} niedostępny!");
        }

        // aktualizacja 
        foreach (var product in Products)
        {
            inventory.RemoveProduct(product, 1);
        }

        Completed = true;
    }
}

class Program
{
    static void Main()
    {
        var tshirt = new Product("T-shirt", 50.0);
        var jeans = new Product("Jeans", 150.0);

        var inventory = new Inventory();
        inventory.AddProduct(tshirt, 10);
        inventory.AddProduct(jeans, 5);

        var cart = new ShoppingCart();
        cart.AddProduct(tshirt);
        cart.AddProduct(jeans);
        cart.AddProduct(tshirt);

        Console.WriteLine($"Suma koszyka: {cart.CalculateTotal()} zł");

        var order = new Order(cart, inventory);
        Console.WriteLine($"Zamówienie zrealizowane: {order.Completed}");
    }
}