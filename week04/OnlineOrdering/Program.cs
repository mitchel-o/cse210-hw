
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address(
            "123 Main Street",
            "New York",
            "NY",
            "USA"
        );

        Customer customer1 = new Customer("John Smith", address1);

        Address address2 = new Address(
            "45 Moi Avenue",
            "Nairobi",
            "Nairobi County",
            "Kenya"
        );
        Customer customer2 = new Customer("Mary Jane", address2);

        Console.WriteLine("Customer 1:");
        Console.WriteLine($"Name: {customer1.GetName()}");
        Console.WriteLine($"Address: {customer1.GetAddress().GetAddress()}");
        Console.WriteLine($"In USA: {customer1.IsInUSA()}");

        Console.WriteLine("\nCustomer 2:");
        Console.WriteLine($"Name: {customer2.GetName()}");
        Console.WriteLine($"Address: {customer2.GetAddress().GetAddress()}");
        Console.WriteLine($"In USA: {customer2.IsInUSA()}");

        Product product1 = new Product("Laptop", "L001", 999.99, 1);
        Product product2 = new Product("Mouse", "M001", 29.99, 2);

        List<Product> products1 = new List<Product> { product1, product2 };

        Order order1 = new Order(customer1, products1);
        Console.WriteLine("\nOrder 1:");
        Console.WriteLine($"Total Cost: ${order1.CalculateTotalCost():0.00}");
        Console.WriteLine($"Packing Label:\n{order1.GetPackingLabel()}");
        Console.WriteLine($"Shipping Label:\n{order1.GetShippingLabel()}");

        Product product3 = new Product("Smartphone", "S001", 699.99, 1);
        Product product4 = new Product("Headphones", "H001", 149.99, 2);
        Product product5 = new Product("Charger", "C001", 19.99, 3);

        List<Product> products2 = new List<Product> { product3, product4, product5 };

        Order order2 = new Order(customer2, products2);
        Console.WriteLine("\nOrder 2:");
        Console.WriteLine($"Total Cost: ${order2.CalculateTotalCost():0.00}");
        Console.WriteLine($"Packing Label:\n{order2.GetPackingLabel()}");
        Console.WriteLine($"Shipping Label:\n{order2.GetShippingLabel()}");
    }
}