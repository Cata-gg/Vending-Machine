using System.Collections.Generic;
using MySql.Data.MySqlClient;
using VendingMachine.Business.Interfaces;
using VendingMachine.Business.Models;
using VendingMachine.Business.Exceptions;

namespace VendingMachine.DataAccess.MySQL
{
    public class MySqlProductRepository : IProductRepository
    {
        private readonly string connectionString =
    $"Server=localhost;Port=3306;Database=VendingMachine;Uid=root;Pwd={Environment.GetEnvironmentVariable("VENDINGMYSQL_PASSWORD")};";

        public IEnumerable<Product> GetAll()
        {
            List<Product> products = new List<Product>();

            using (MySqlConnection connection =
                   new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Products";

                using (MySqlCommand command =
                       new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Product product = new Product
                            {
                                ColumnId = reader.GetInt32("ColumnId"),
                                Name = reader.GetString("Name"),
                                Price = reader.GetDecimal("Price"),
                                Quantity = reader.GetInt32("Quantity")
                            };

                            products.Add(product);
                        }
                    }
                }
            }

            return products;

        }
        public Product GetByColumn(int columnId)
        {
            using (MySqlConnection connection =
                   new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Products WHERE ColumnId = @columnId";

                using (MySqlCommand command =
                       new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@columnId", columnId);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Product
                            {
                                ColumnId = reader.GetInt32("ColumnId"),
                                Name = reader.GetString("Name"),
                                Price = reader.GetDecimal("Price"),
                                Quantity = reader.GetInt32("Quantity")
                            };
                        }
                    }
                }
            }

            throw new InvalidColumnException();
        }
        public void Update(Product product)
        {
            using (MySqlConnection connection =
                   new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = @"UPDATE Products
                         SET Name = @name,
                             Price = @price,
                             Quantity = @quantity
                         WHERE ColumnId = @columnId";

                using (MySqlCommand command =
                       new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", product.Name);
                    command.Parameters.AddWithValue("@price", product.Price);
                    command.Parameters.AddWithValue("@quantity", product.Quantity);
                    command.Parameters.AddWithValue("@columnId", product.ColumnId);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        throw new InvalidColumnException();
                    }
                }
            }
        }

    }
}