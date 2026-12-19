using System.Collections.Generic;
using VendingMachine.Business.Models;

namespace VendingMachine.Business.Interfaces
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();

        Product GetByColumn(int columnId);

        void Add(Product product);

        void Update(Product product);
    }
}