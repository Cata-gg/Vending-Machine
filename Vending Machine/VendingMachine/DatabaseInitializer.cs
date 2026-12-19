using System.Linq;
using VendingMachine.Business.Interfaces;
using VendingMachine.Business.Models;

namespace VendingMachine
{
    internal class DatabaseInitializer
    {
        private readonly IProductRepository repository;

        public DatabaseInitializer(IProductRepository repository)
        {
            this.repository = repository;
        }

        public void Initialize()
        {
            if (repository.GetAll().Any())
                return;

            repository.Add(new Product
            {
                ColumnId = 1,
                Name = "Cola",
                Price = 1.50m,
                Quantity = 10
            });

            repository.Add(new Product
            {
                ColumnId = 2,
                Name = "Water",
                Price = 1.00m,
                Quantity = 5
            });

            repository.Add(new Product
            {
                ColumnId = 3,
                Name = "Chips",
                Price = 2.00m,
                Quantity = 8
            });
        }
    }
}