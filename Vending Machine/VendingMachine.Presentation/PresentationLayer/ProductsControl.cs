using System;
using System.Collections.Generic;
using VendingMachine.Business.Models;


namespace VendingMachine.Presentation.PresentationLayer
{
    internal class ProductsControl : DisplayBase
    {
        private readonly IEnumerable<Product> products;

        public ProductsControl(IEnumerable<Product> products)
        {
            this.products = products ?? throw new ArgumentNullException(nameof(products));
        }

        public void Display()
        {
            Console.WriteLine("Available products:");
            Console.WriteLine(new string('-', 79));

            foreach (var product in products)
            {
                if (product.Quantity == 0)
                {
                    Console.WriteLine($"[{product.ColumnId}] {product.Name,-20} ${product.Price:F2} lei  (Out of stock)");
                }
                else
                {
                    Console.WriteLine($"[{product.ColumnId}] {product.Name,-20} ${product.Price:F2} lei  ({product.Quantity} left)");
                }
            }

            Console.WriteLine(new string('-', 79));
        }
    }
}
