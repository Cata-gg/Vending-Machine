using System.Collections.Generic;
using VendingMachine.Business.Models;

namespace VendingMachine.Business.Interfaces
{
    public interface IShelfView
    {
        void DisplayProducts(IEnumerable<Product> products);
    }
}