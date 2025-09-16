using PROJECT_2.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROJECT_2.Model
{
    public class SeedData
    {
        public static void seed(SalesDatabase context)
        {

            var products = new List<Product>();
            var rnd = new Random();
            for (int i = 0; i < 10; i++)
            {
                products.Add(new Product
                {
                    Name = "Product " + i,
                    Price = rnd.Next(10, 100),
                    Quantity = rnd.Next(1, 50)
                });
            }

            context.Products.AddRange(products);
            context.SaveChanges();
        }

    }
}
