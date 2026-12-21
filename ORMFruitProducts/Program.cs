
using Microsoft.EntityFrameworkCore;
using TransflowerFruitProducts.Data;
using TransflowerFruitProducts.Entities;

class Program
{
    static async Task Main(string[] args)
    {
        using var context = new FruitProductsDbContext();

        Console.WriteLine("Transflower Fruits-Products Management");
        Console.WriteLine("--------------------------------------");

        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n1. Add Fruit-Product");
            Console.WriteLine("2. Display all Fruits");
            Console.WriteLine("3. Update FruitProduct");
            Console.WriteLine("4. Delete FruitProduct");
            Console.WriteLine("5. Exit");

            Console.WriteLine("\nEnter Choice:");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await AddProduct(context);
                    break;

                case "2":
                    await DisplayProducts(context);
                    break;

                case "3":
                    await UpdateProduct(context);
                    break;

                case "4":
                    await DeleteProduct(context);
                    break;

                case "5":
                    exit = true;
                    Console.WriteLine("Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid Choice. Try again.");
                    break;
            }
        }
    }

    // CREATE
    static async Task AddProduct(FruitProductsDbContext context)
    {
        Console.WriteLine("Enter Product Name:");
        string? name = Console.ReadLine();

        Console.WriteLine("Enter Product Description:");
        string? description = Console.ReadLine();

        Console.WriteLine("Enter Product Stock:");
        string? stock = Console.ReadLine();

        Console.WriteLine("Enter Product Price:");
        string? price = Console.ReadLine();

        Product p = new Product
        {
            PName = name,
            PDescription = description,
           Stock = int.Parse(stock!),
            Price = int.Parse(price!)
        };

        context.Products.Add(p);

        await context.SaveChangesAsync();

        Console.WriteLine($"Fruit Added Successfully. ID: {p.PId}");
    }

    // READ
    static async Task DisplayProducts(FruitProductsDbContext context)
    {
        var products = await context.Products
                                    .AsNoTracking()
                                    .ToListAsync();

        Console.WriteLine("\nFruit Records");
        Console.WriteLine("--------------------------------");

        foreach (var fp in products)
        {
            Console.WriteLine(
                $"{fp.PId} | {fp.PName} | {fp.PDescription} | {fp.Price} | {fp.Stock}");
        }
    }

    // UPDATE
    static async Task UpdateProduct(FruitProductsDbContext context)
    {
        Console.WriteLine("Enter Product ID:");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Product ID.");
            return;
        }

        var fp = await context.Products.FindAsync(id);

        if (fp == null)
        {
            Console.WriteLine("Product not found.");
            return;
        }

        Console.WriteLine("Enter New Product Name:");
        fp.PName = Console.ReadLine();

        Console.WriteLine("Enter New Product Description:");
        fp.PDescription = Console.ReadLine();

        Console.WriteLine("Enter New Product Stock:");
        fp.Stock = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Enter New Product Price:");
        fp.Price = int.Parse(Console.ReadLine()!);

        await context.SaveChangesAsync();

        Console.WriteLine("Product Updated Successfully!");
    }

    // DELETE
    static async Task DeleteProduct(FruitProductsDbContext context)
    {
        Console.WriteLine("Enter Product ID:");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Product ID.");
            return;
        }

        var fp = await context.Products.FindAsync(id);

        if (fp == null)
        {
            Console.WriteLine("Product not found.");
            return;
        }

        context.Products.Remove(fp);

        await context.SaveChangesAsync();

        Console.WriteLine("Product Deleted Successfully.");
    }
}
