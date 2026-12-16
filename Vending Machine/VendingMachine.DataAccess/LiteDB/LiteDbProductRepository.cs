using System;
using LiteDB;
using System.Collections.Generic;
using VendingMachine.Business.Exceptions;
using VendingMachine.Business.Interfaces;
using VendingMachine.Business.Models;

namespace VendingMachine.DataAccess.LiteDB
{
    public class LiteDbProductRepository : IProductRepository , IDisposable
    {
        private readonly LiteDatabase database;
        private readonly ILiteCollection<Product> products;
        public LiteDbProductRepository()
        {
            BsonMapper.Global.Entity<Product>()
                .Id(p => p.ColumnId);

            database = new LiteDatabase(@"VendingMachine.db");

            products = database.GetCollection<Product>("products");

            if (!products.Exists(p => true))
            {
                products.InsertBulk(new List<Product>
        {
            new Product { ColumnId = 1, Name = "Cola", Price = 1.50m, Quantity = 10 },
            new Product { ColumnId = 2, Name = "Water", Price = 1.00m, Quantity = 5 },
            new Product { ColumnId = 3, Name = "Chips", Price = 2.00m, Quantity = 8 }
        });
            }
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

        public void Dispose()
        {
            database.Dispose();
        }
        public void Update(Product product)
        {
            if (!products.Update(product))
            {
                throw new InvalidColumnException();
            }
        }
    }
}