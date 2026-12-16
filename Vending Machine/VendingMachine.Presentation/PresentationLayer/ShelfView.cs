using System;
using System.Collections.Generic;
using VendingMachine.Business.Interfaces;
using VendingMachine.Business.Models;

namespace VendingMachine.Presentation.PresentationLayer
{
    public class ShelfView : DisplayBase, IShelfView
    {
        public void DisplayProducts(IEnumerable<Product> products)
        {
            Console.WriteLine("\n--- Products ---");

            foreach (Product product in products)
            {
                string stockMessage = product.Quantity == 0
                    ? "(Out of stock)"
                    : $"({product.Quantity} left)";

                Console.WriteLine(
                    $"[{product.ColumnId}] {product.Name,-20} {product.Price:F2} lei   {stockMessage}");
            }

            Console.WriteLine("----------------\n");
        }
    }
}