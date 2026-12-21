using Microsoft.EntityFrameworkCore;
using   TransflowerFruitProducts.Entities;

namespace TransflowerFruitProducts.Data;



public class FruitProductsDbContext: DbContext
{
    public DbSet<Product> Products {get;set;}

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string connectionString ="Server=localhost;Database=practice;User ID =root;Password=sakshi1805 ;";
            optionsBuilder.UseMySQL(connectionString);
        }
    }
}