using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 

namespace POS
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }

      

        public List<SaleItem> Saless { get; set; } //one to many

        public Product()
        {
            Saless = new List<SaleItem>();
        }
    }
}
