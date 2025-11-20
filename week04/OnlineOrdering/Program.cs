using System;

class Program
{
    static void Main(string[] args)
    {
        // CUSTOMER 1 - USA Customer
        Address address1 = new Address("123 Apple Rd", "Austin", "TX", "USA");
        Customer customer1 = new Customer("John Carter", address1);

        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Mouse", "A12", 10.50, 2));
        order1.AddProduct(new Product("Keyboard", "B90", 25.00, 1));

        // CUSTOMER 2 - Non-USA Customer
        Address address2 = new Address("45 Street Lane", "Toronto", "ON", "Canada");
        Customer customer2 = new Customer("Daniel Stone", address2);

        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("USB Cable", "C33", 5.00, 3));
        order2.AddProduct(new Product("Laptop Stand", "D88", 40.00, 1));

        // DISPLAY RESULTS
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine("Total Cost: $" + order1.GetTotalCost());
        Console.WriteLine("\n--------------------------------------\n");

        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine("Total Cost: $" + order2.GetTotalCost());
    }
}
