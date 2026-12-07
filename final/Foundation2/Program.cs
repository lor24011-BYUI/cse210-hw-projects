using System;

class Program
{
    static void Main(string[] args)
    {
        // Order 1: USA Customer

        Address address1 = new Address("123 Main Street", "Rexburg", "ID", "USA");
        Customer customer1 = new Customer("Alice Jhonson", address1);
        Order order1 = new Order(customer1, products);

        // Order details
        order1.AddProduct(new Product("Wireless Ergonomic Mouse", "MSE-101", 29.99, 2)); 
        order1.AddProduct(new Product("Mechanical Keyboard", "KBD-204", 89.50, 1)); 
        order1.AddProduct(new Product("USB-C Hub Adapter", "USB-309", 19.99, 1));

        // Order 2: Canada Customer
        Address address2 = new Address("456 Maple Leaf Ave", "Toronto", "ON", "Canada"); 
        Customer customer2 = new Customer("Bob Smith", address2); 
        Order order2 = new Order(customer2, ); 

        // Order details
        order2.AddProduct(new Product("UltraWide 27 Monitor", "MON-502", 249.99, 1)); 
        order2.AddProduct(new Product("HDMI 2.1 Cable 6ft", "CBL-112", 12.49, 3));

        // DISPLAY ORDERS

        // Order 1
        Console.WriteLine("==================================================");
        Console.WriteLine("                     ORDER #1                     ");
        Console.WriteLine("==================================================");
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"Total Price: ${order1.CalculateTotalCost():f2}\n");


        // Order 2
        Console.WriteLine("==================================================");
        Console.WriteLine("                     ORDER #2                     ");
        Console.WriteLine("==================================================");
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"Total Price: ${order2.CalculateTotalCost():f2}\n");
    }
}