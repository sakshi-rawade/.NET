
using MySql.Data.MySqlClient;
using ProductsWebAPI.Models;
using ProductsWebAPI.Repositories.Interfaces;

namespace ProductsWebAPI.Repositories;

public class ProductDbRepository : IProductRepository
{
    string connectionString =
        "Server=localhost;Port=3306;Database=connection;User ID=root;Password=sakshi1805;";


    // 1. GET ALL PRODUCTS
    public async Task<List<Product>> GetAllAsync()
    {
        List<Product> products = new List<Product>();

        using MySqlConnection connection = new MySqlConnection(connectionString);

        await connection.OpenAsync();

        // SQL query to fetch all products
        string query = "SELECT * FROM products";

        MySqlCommand queryCommand = new MySqlCommand(query, connection);

        // ExecuteReader reads multiple records from database
        using (MySqlDataReader reader = (MySqlDataReader)await queryCommand.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                Product product = new Product();

                product.Id = Convert.ToInt32(reader["id"]);
                product.Name = reader["name"].ToString()!;
                product.Price = Convert.ToDecimal(reader["price"]);
                product.Category = reader["category"].ToString()!;

                products.Add(product);
            }
        }

        return products;
    }


    // 2. GET PRODUCT BY ID
    public async Task<Product?> GetByIdAsync(int id)
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);

        await connection.OpenAsync();

        // SQL query to fetch product using ID
        string query = "SELECT * FROM products WHERE id = @id";

        MySqlCommand queryCommand = new MySqlCommand(query, connection);

        queryCommand.Parameters.AddWithValue("@id", id);

        using (MySqlDataReader reader = (MySqlDataReader)await queryCommand.ExecuteReaderAsync())
        {
            if (await reader.ReadAsync())
            {
                Product product = new Product();

                product.Id = Convert.ToInt32(reader["id"]);
                product.Name = reader["name"].ToString()!;
                product.Price = Convert.ToDecimal(reader["price"]);
                product.Category = reader["category"].ToString()!;

                return product;
            }
        }

        // Return null if product is not found
        return null;
    }


    // 3. ADD NEW PRODUCT
    public async Task<Product> AddAsync(Product product)
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);

        await connection.OpenAsync();

        // SQL query to insert a new product
        string insertSql =
            "INSERT INTO products (name, price, category) " +
            "VALUES (@name, @price, @category)";

        MySqlCommand insertCommand = new MySqlCommand(insertSql, connection);

        insertCommand.Parameters.AddWithValue("@name", product.Name);
        insertCommand.Parameters.AddWithValue("@price", product.Price);
        insertCommand.Parameters.AddWithValue("@category", product.Category);

        // ExecuteNonQuery performs INSERT operation
        await insertCommand.ExecuteNonQueryAsync();

        // Get the automatically generated product ID
        product.Id = Convert.ToInt32(insertCommand.LastInsertedId);

        return product;
    }


    // 4. UPDATE EXISTING PRODUCT
    public async Task<bool> UpdatedAsync(int id, Product product)
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);

        await connection.OpenAsync();

        // SQL query to update product details using ID
        string updateSql =
            "UPDATE products SET name = @name, price = @price, " +
            "category = @category WHERE id = @id";

        MySqlCommand updateCommand = new MySqlCommand(updateSql, connection);

        updateCommand.Parameters.AddWithValue("@id", id);
        updateCommand.Parameters.AddWithValue("@name", product.Name);
        updateCommand.Parameters.AddWithValue("@price", product.Price);
        updateCommand.Parameters.AddWithValue("@category", product.Category);

        // ExecuteNonQuery returns number of affected rows
        int rowsAffected = await updateCommand.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }


    // 5. DELETE PRODUCT
    public async Task<bool> DeleteAsync(int id)
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);

        await connection.OpenAsync();

        // SQL query to delete product using ID
        string deleteSql = "DELETE FROM products WHERE id = @id";

        MySqlCommand deleteCommand = new MySqlCommand(deleteSql, connection);

        deleteCommand.Parameters.AddWithValue("@id", id);

        // ExecuteNonQuery returns number of deleted rows
        int rowsAffected = await deleteCommand.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }
}
