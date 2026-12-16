using System.Collections.Generic;
using VendingMachine.Business.Models;
namespace VendingMachine.Business.Interfaces
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product GetByColumn(int columnId);
        void Update(Product product);
    }
}
