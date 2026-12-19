
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using VendingMachine.Business.Interfaces;
using VendingMachine.Business.Models;
using VendingMachine.Business.Exceptions;

namespace VendingMachine.DataAccess.MySQL
{
    public class MySqlProductRepository : IProductRepository
    {
        private readonly string connectionString;

        public MySqlProductRepository(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
            this.connectionString = connectionString;
        }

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
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            ColumnId = reader.GetInt32("ColumnId"),
                            Name = reader.GetString("Name"),
                            Price = reader.GetDecimal("Price"),
                            Quantity = reader.GetInt32("Quantity")
                        });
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

                string query =
                    "SELECT * FROM Products WHERE ColumnId = @columnId";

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

        public void Add(Product product)
        {
            ArgumentNullException.ThrowIfNull(product);

            using (MySqlConnection connection =
                   new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = @"INSERT INTO Products
                                 (ColumnId, Name, Price, Quantity)
                                 VALUES
                                 (@columnId, @name, @price, @quantity)";

                using (MySqlCommand command =
                       new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@columnId", product.ColumnId);
                    command.Parameters.AddWithValue("@name", product.Name);
                    command.Parameters.AddWithValue("@price", product.Price);
                    command.Parameters.AddWithValue("@quantity", product.Quantity);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void Update(Product product)
        {
            ArgumentNullException.ThrowIfNull(product);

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
