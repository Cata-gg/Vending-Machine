
using System;
using System.Collections.Generic;
using LiteDB;
using VendingMachine.Business.Exceptions;
using VendingMachine.Business.Interfaces;
using VendingMachine.Business.Models;

namespace VendingMachine.DataAccess.LiteDB
{
    public class LiteDbProductRepository : IProductRepository, IDisposable
    {
        private readonly LiteDatabase database;
        private readonly ILiteCollection<Product> products;

        public LiteDbProductRepository(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            BsonMapper.Global.Entity<Product>().Id(p => p.ColumnId);

            database = new LiteDatabase(connectionString);
            products = database.GetCollection<Product>("products");
        }

        public IEnumerable<Product> GetAll()
        {
            return products.FindAll();
        }

        public Product GetByColumn(int columnId)
        {
            Product product = products.FindOne(p => p.ColumnId == columnId);

            if (product == null)
            {
                throw new InvalidColumnException();
            }

            return product;
        }

        public void Add(Product product)
        {
            ArgumentNullException.ThrowIfNull(product);

            products.Insert(product);
        }

        public void Update(Product product)
        {
            ArgumentNullException.ThrowIfNull(product);

            if (!products.Update(product))
            {
                throw new InvalidColumnException();
            }
        }

        public void Dispose()
        {
            database.Dispose();
        }
    }
}
