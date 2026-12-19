using System;
using System.Linq;
using System.Collections.Generic;
using VendingMachine.Business.Interfaces;
using VendingMachine.Business.Models;
using VendingMachine.Business.Exceptions;

namespace VendingMachine.DataAccess.InMemory
{
    public class InMemoryProductRepository : IProductRepository
    {
        private readonly List<Product> products = new List<Product>();

        public IEnumerable<Product> GetAll()
        {
            return products.Select(product => new Product
            {
                ColumnId = product.ColumnId,
                Name = product.Name,
                Price = product.Price,
                Quantity = product.Quantity
            }).ToList();
        }

        public Product GetByColumn(int columnId)
        {
            foreach (Product product in products)
            {
                if (product.ColumnId == columnId)
                {
                    return new Product
                    {
                        ColumnId = product.ColumnId,
                        Name = product.Name,
                        Price = product.Price,
                        Quantity = product.Quantity
                    };
                }
            }

            throw new InvalidColumnException();
        }

        public void Add(Product product)
        {
            ArgumentNullException.ThrowIfNull(product);

            products.Add(new Product
            {
                ColumnId = product.ColumnId,
                Name = product.Name,
                Price = product.Price,
                Quantity = product.Quantity
            });
        }

        public void Update(Product product)
        {
            ArgumentNullException.ThrowIfNull(product);

            Product existingProduct = GetStoredProduct(product.ColumnId);

            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.Quantity = product.Quantity;
        }

        private Product GetStoredProduct(int columnId)
        {
            return products.FirstOrDefault(p => p.ColumnId == columnId)
                ?? throw new InvalidColumnException();
        }
    }
}