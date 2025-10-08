using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS
{

    public class SaleItem
    {
        //Product item;
        //int SoldQty;
        //double subtotal;
        //int Salesid;

        public Product item { get; set; }
        public int SoldQty { get; set; }
        public double subtotal { get; set; }
        public int Salesid { get; set; }

        public double  payment { get; set; }


        public SaleItem(Product product, int qty, double price, int salesid, double pay)
        {
            item = product;
            SoldQty = qty;
            subtotal = price;
            Salesid = salesid;
            payment = pay;

        }
    }

    //public class SaleMain  
    //{
    //    //public static int SaleId = 0;
    //    //public int Id { get; } = Interlocked.Increment(ref SaleId);
    //    ////public string Name { get; set; }

    //    public int QuantitySold { get; set; }
    //    public DateTime saleDate { get; set; }

    //public int SalesId { get; set; }
    //public List<SaleItem> products { get; set; } // one to many

    //    public SaleMain()
    //    {
    //        products = new List<SaleItem>();
    //    }
    //    //public int getSaleId(int SaleId)
    //    //{
    //    //    Interlocked.Increment(ref SaleId);
    //    //    return SaleId;

    //    //}


    //}

    //}
}
