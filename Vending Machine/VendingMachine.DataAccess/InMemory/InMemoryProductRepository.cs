
using System.Collections.Generic;
using VendingMachine.Business.Interfaces;
using VendingMachine.Business.Models;
using VendingMachine.Business.Exceptions;

namespace VendingMachine.DataAccess.InMemory
{
    public class InMemoryProductRepository : IProductRepository
    {
        private readonly List<Product> products = new List<Product>
        {
            new Product { ColumnId = 1, Name = "Cola", Price = 1.50m, Quantity = 10 },
            new Product { ColumnId = 2, Name = "Water", Price = 1.00m, Quantity = 5 },
            new Product { ColumnId = 3, Name = "Chips", Price = 2.00m, Quantity = 8 }
        };

        public IEnumerable<Product> GetAll() => products;

        public Product GetByColumn(int columnId)
        {
            foreach (Product product in products)
            {
                if (product.ColumnId == columnId)
                {
                    return product;
                }
            }

            throw new InvalidColumnException();
        }

        public void Update(Product product)
        {
            Product existingProduct = GetByColumn(product.ColumnId);

            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.Quantity = product.Quantity;
        }
    }
}
