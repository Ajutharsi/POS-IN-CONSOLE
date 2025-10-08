using Microsoft.VisualBasic;
using System.Collections.Immutable;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using System.Xml.Schema;

namespace POS
{

    public class Program
    {
        static List<Product> products = new List<Product>();
        static List<SaleItem> Saless = new List<SaleItem>();
        static List<SalesReceipt> receipt = new List<SalesReceipt>();
        static List<Stocks> stock = new List<Stocks>();



        static void Main(string[] args)
        {
            SampleData();
            MainMenu();
        }


        static public void SampleData()
        {
            products.Add(new Product { Id = 1, Name = "pen", Price = 100.00, Quantity = 40 });
            Product pro = new Product
            {
                Id = 1,
                Name = "Pen",
                Quantity = 2,
                Price = 200.00,
            };

            Saless.Add(new SaleItem(pro, 2, 100.00, 1, 500.00));
            stock.Add(new Stocks
            {
                item4 = products.FirstOrDefault(),
                StocksId = 1
            });

            receipt.Add(new SalesReceipt
            {
                ReceiptId = 1,
                item2 = Saless.FirstOrDefault()
            });


        }
        static public void MainMenu()
        {
        lblMainmenu:

            Console.WriteLine("\n - - - - - SALES MANAGEMENT SYSTEM - - - - - \n");

            Console.WriteLine("               -------- MAIN MENU --------              ");
            Console.WriteLine("               ---------------------------              ");
            Console.WriteLine();
            Console.WriteLine("              [1] Product\n" +
                              "              [2] Sales\n" +
                              "              [3] Stock\n" +
                              "              [4] Exit");

            Console.WriteLine(" \n ********************************************************* \n");
        //Console.ReadLine();
        lstart:
            Console.WriteLine("Enter your choice Number [ 1 to 3 ]");

            string mainmenu = Console.ReadLine();
            Console.WriteLine();
            switch (mainmenu)
            {
                case "1":

                    Products();
                    break;

                case "2":
                    Sales();
                    break;

                case "3":
                    Stocks();
                    break;

                case "4":
                    Console.Clear();
                    System.Environment.Exit(3);
                    Console.ReadLine();
                    break;

                default:
                    Console.WriteLine("Invalid choice....!!!");
                    goto lstart;
                    break;
            }

            Console.ReadLine();
        }

        /// Product 
        static void Products()
        {
            Console.Clear();
        lblProducts:
            Console.WriteLine("\n- - - - - - - - - - Products - - - - - - - - - - ");

            Console.WriteLine("\n        " +
                "[1] Add Product \n        " +
                "[2] Update Product\n        " +
                "[3] Delete Product\n       " +
                " [4] Search Product\n        " +
                "[5] View Product\n        " +
                "[6] MainMenu");
            Console.WriteLine();

        lblAdd:
            Console.WriteLine("Enter your choice number ");
            string select = Console.ReadLine();
            //Console.WriteLine();
            // Console.Read();

            switch (select)
            {
                case "1":
                    Console.Clear();
                    Addproduct();
                    goto lblProducts;
                    break;


                case "2":
                    Console.Clear();
                    Updateproduct();
                    goto lblProducts;
                    break;

                case "3":
                    Console.Clear();
                    Deleteproduct();

                    goto lblProducts;
                    break;
                case "4":
                    Console.Clear();
                    SearchProduct();

                    goto lblProducts;
                    break;
                case "5":
                    Console.Clear();
                    viewProduct();
                    goto lblProducts;
                    break;
                case "6":
                    Console.Clear();
                    MainMenu();
                    break;
                default:
                    Console.WriteLine("Invalid choice...!");
                    goto lblProducts;
                    break;

            }
        }
        // View Product
        public static void viewProduct()
        {
            Console.WriteLine();
            Console.WriteLine("***************** Products ******************");
            Console.WriteLine();

            // Data Table 
            DataTable ProductTable = new DataTable();
            ProductTable.Columns.Add("Product_ID", typeof(int));
            ProductTable.Columns.Add("Product_Name", typeof(string));
            ProductTable.Columns.Add("Product_Price", typeof(double));
            ProductTable.Columns.Add("Product_Quantity", typeof(int));

            foreach (var item in products)
            {
                ProductTable.Rows.Add(item.Id, item.Name, item.Price, item.Quantity);
            }


            DisplayDataTable(ProductTable);
            Console.ReadLine();

        }

        // View Product in Data Table Format
        public static void DisplayDataTable(DataTable table)
        {
            foreach (DataColumn column in table.Columns)
            {
                Console.Write($"{column.ColumnName,-15}");
            }

            Console.WriteLine();
            foreach (DataRow row in table.Rows)
            {
                foreach (var item in row.ItemArray)
                {
                    Console.Write($"{item,-15}");
                }
                Console.WriteLine();
            }
        }

        // Add Product
        public static void Addproduct()
        {

            Console.WriteLine();
            Console.WriteLine("************ Add New Product ************* ");
            Console.WriteLine();
            int maxid = products.Max(z => z.Id) + 1;
            Console.WriteLine("The Product Id is : " + maxid);

        LblName:
            Console.Write("Enter Product Name : ");
            string Name = Console.ReadLine();
            double a;
            int b;
            if (string.IsNullOrEmpty(Name) || string.IsNullOrWhiteSpace(Name))
            {
                Console.WriteLine("Product Name Must be character...");
                goto LblName;
            }
            else if (double.TryParse(Name, out a) || int.TryParse(Name, out b))
            {
                Console.WriteLine("Invalid Product Name...");
                goto LblName;
            }

        lblPrice:
            Console.Write("Enter product price:");
            double price = double.Parse(Console.ReadLine());
            Console.Write("Enter product quantity:");
            int quantity = int.Parse(Console.ReadLine());

            Product product = new Product()
            {
                Id = maxid,
                Name = Name,
                Price = price,
                Quantity = quantity

            };
            products.Add(product);
            int stockmaxid = stock.Max(x => x.StocksId) + 1;
            stock.Add(new Stocks
            {
                item4 = product,
                StocksId = stockmaxid
            });

            //int stockid = 0;
            //foreach (var item in products)
            //{

            //    Stocks st = new Stocks()
            //    {
            //        item4 = item,
            //        StocksId = stockid + 1
            //    };
            //    stock.Add(st);
            //    stockid++;
            //}
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("products added successfully.......");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();

            viewProduct();
            Console.Write(" \n Do you want to Add Any products [Y / N] :  ");
            string option = Console.ReadLine();
            if (option == "Y" || option == "y")
            {
                Console.Clear();
                Addproduct();

            }
            else if (option == "N" || option == "n")
            {
                Console.Clear();
                Products();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid Option ");
                Console.ForegroundColor = ConsoleColor.White;
                Products();
            }

        }

        // Delete Product
        public static void Deleteproduct()
        {
            Console.WriteLine();
            Console.WriteLine("************ Delete Products ***********");
            Console.WriteLine();
            Console.WriteLine("Enter the product id you want to delete");
            int productID = int.Parse(Console.ReadLine());

            //find product in list
            var productToDelete = products.FirstOrDefault(p => p.Id == productID);

            if (productToDelete != null)
            {
                products.Remove(productToDelete);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("product deleted successfully.");
                Console.ForegroundColor = ConsoleColor.White;

                viewProduct();
                Console.ReadLine();
                Console.Clear();
            }
            else
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("product not found.please check the Id.");
                Console.ForegroundColor = ConsoleColor.White;
        }

        // Update Product
        public static void Updateproduct()
        {
        lblstart:
            Console.WriteLine();
            Console.WriteLine("***********  Update Products Details *********** ");

            Console.WriteLine("\n        " +
                "[1] Product  Price \n        " +
                "[2] Product  Quantity\n        ");

            Console.WriteLine("Enter The option you want to Update....");
            string option = Console.ReadLine();
            switch (option)
            {
                case "1": //  Update the Product Price
                    viewProduct();
                    Console.WriteLine("Enter the id of the products you want to update:");
                    int productID = int.Parse(Console.ReadLine());
                    var productToUpdate = products.FirstOrDefault(p => p.Id == productID);
                    if (productToUpdate != null)
                    {
                        Console.WriteLine("Enter the new price:");
                        double newPrice = double.Parse(Console.ReadLine());
                        productToUpdate.Price = newPrice;
                    }
                    break;
                case "2": // Update the Product Quantity
                    viewProduct();
                    Console.WriteLine("Enter the id of the products you want to update:");
                    int productID1 = int.Parse(Console.ReadLine());
                    var productToUpdate1 = products.FirstOrDefault(p => p.Id == productID1);
                    Console.WriteLine("Enter product new quantity:");
                    int newQuantity = int.Parse(Console.ReadLine());
                    productToUpdate1.Quantity = newQuantity;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid Choice..");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Clear();
                    goto lblstart;
                    break;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Prouducts updated successfully.");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();
            viewProduct();
            Console.ReadLine();

        }

        // Search Product
        public static void SearchProduct()
        {
            Console.WriteLine();
            Console.WriteLine("********* Search Products ***********");
            Console.WriteLine();

            Console.WriteLine("\n        " +
                "[1] Filter By Product Id  \n        " +
                "[2] Filter By Product Name\n        " +
                "[3] Filter By Price\n        " +
                "[4] Filter By Quantity"
                );
            Console.WriteLine();
            Console.WriteLine("Enter the Choice You Want to Search......");
            string option = Console.ReadLine();
            switch (option)
            {
                case "1": //  Filter By Product Id
                lblproid:
                    Console.Write("Enter the Product Id : ");
                    int productID = int.Parse(Console.ReadLine());
                    List<Product> ProductIdSearch = new List<Product>(products.Where(x => x.Id == productID));
                    if (ProductIdSearch.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("This product Id Not found");
                        Console.ForegroundColor = ConsoleColor.White;
                        goto lblproid;
                    }

                    FilterViewDataTable(ProductIdSearch);
                    break;
                case "2": // Filter By Product Name 
                lblNam:
                    Console.Write("Enter the Product Name : ");
                    string name = Console.ReadLine();
                    ProductIdSearch = new List<Product>(products.Where(x => x.Name == name));
                    if (ProductIdSearch.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("This product Name Not found");
                        Console.ForegroundColor = ConsoleColor.White;
                        goto lblNam;
                    }
                    FilterViewDataTable(ProductIdSearch);
                    break;

                case "3": //  Filter By Price
                lblpr:
                    Console.Write("Enter the Product  Price : ");
                    double price = double.Parse(Console.ReadLine());
                    ProductIdSearch = new List<Product>(products.Where(x => x.Price == price));
                    if (ProductIdSearch.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("This product price Not found");
                        Console.ForegroundColor = ConsoleColor.White;
                        goto lblpr;
                    }
                    FilterViewDataTable(ProductIdSearch);
                    break;

                case "4": // Filter By Quantity
                lblqqty:
                    Console.Write("Enter the Product Quantity : ");
                    int Quantity = int.Parse(Console.ReadLine());
                    ProductIdSearch = new List<Product>(products.Where(x => x.Quantity == Quantity));
                    if (ProductIdSearch.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("This product quantity Not found");
                        Console.ForegroundColor = ConsoleColor.White;
                        goto lblqqty;
                    }
                    FilterViewDataTable(ProductIdSearch);
                    break;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid Option ");
                    Console.ForegroundColor = ConsoleColor.White;
                    Products();
                    break;
            }
        }

        public static void FilterViewDataTable(List<Product> product)
        {

            Console.WriteLine();
            // Data Table 
            DataTable ProductTable = new DataTable();
            ProductTable.Columns.Add("Product_ID", typeof(int));
            ProductTable.Columns.Add("Product_Name", typeof(string));
            ProductTable.Columns.Add("Product_Price", typeof(double));
            ProductTable.Columns.Add("Product_Quantity", typeof(int));


            foreach (var item in product)
            {
                ProductTable.Rows.Add(item.Id, item.Name, item.Price, item.Quantity);
            }

            DisplayDataTable(ProductTable);


            Console.Write(" \n Do you want to Filter Any Option [Y / N] :  ");
            string option = Console.ReadLine();
            if (option == "Y" || option == "y")
            {
                Console.Clear();
                SearchProduct();
            }
            else if (option == "N" || option == "n")
            {
                Console.Clear();
                Products();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid Option ");
                Console.ForegroundColor = ConsoleColor.White;
                SearchProduct();
            }

        }



        /// Sales
        static void Sales()
        {
            Console.Clear();
        lblPurches:
            Console.WriteLine("\n- - - - - - - - - -Sales - - - - - - - - - -");

            Console.WriteLine("        [1] Add Sales   \n " +
                              "       [2] View Sales  \n " +
                              "       [3] Delete Sales\n " +
                              "       [4] Update Sales\n " +
                              "       [5] View  Receipt\n " +
                              "       [6] MainMenu ");


        lblPur:
            Console.WriteLine("\nEnter your choice Number .........!!!");
            string option1 = Console.ReadLine();
            Console.WriteLine();
        lblOption1:
            switch (option1)
            {
                case "1":
                    Console.Clear();
                    AddSales();
                    goto lblPurches;
                    break;

                case "2":
                    Console.Clear();
                    ViewSales();
                    goto lblPurches;
                    break;

                case "3":
                    Console.Clear();
                    DeleteSales();
                    goto lblPurches;
                    break;

                case "4":
                    Console.Clear();
                    UpdateSales();
                    break;
                case "5":
                    Console.Clear();
                    ViewReceiptforSales();
                    break;
                case "6":
                    Console.Clear();
                    MainMenu();
                    break;

                default:
                    Console.WriteLine("Invalid choice...!!!");
                    goto lblPur;
                    break;
            }
        }

        // Add Sales

        public static void AddSales()
        {

            Console.WriteLine("************ Add Sales ************");
            Console.WriteLine();

            // Get Sales id

            int salesid = Saless.Max(x => x.Salesid) + 1;
            Console.WriteLine("The Sales id is : " + salesid);
        lblproId:

            // get Product id
            Console.Write("Enter The Product Id : ");
            int Id = int.Parse(Console.ReadLine());

            // Check the Product id in product list
            var check = products.Any(x => x.Id == Id);
            if (check == false)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Enter the Correct Product Id");
                Console.ForegroundColor = ConsoleColor.White;

                goto lblproId;
            }
            // get product Name
            var X = products.Where(c => c.Id == Id).FirstOrDefault();
            Console.WriteLine("The Product is :" + X.Name);

            // Get Price
            double unitprice = X.Price;
            Console.WriteLine("The Unit Price is : " + X.Price);

        lblproQty:
            Console.Write("Enter the quantity : ");
            int qty = int.Parse(Console.ReadLine());
            // Check the quantity in product list
            int qcheck = stock.Where(x => x.item4.Id == Id).Select(x => x.item4.Quantity).FirstOrDefault();
            if (qcheck < qty)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("products are not enough ");
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.WriteLine("Available Product quantities are " + qcheck);
                Console.ForegroundColor = ConsoleColor.White;
                goto lblproQty;
            }

            double total = (unitprice * qty);
            Console.WriteLine("Total Payment is : " + total);

            Product pro = new Product
            {
                Id = X.Id,
                Name = X.Name,
                Quantity = qty,
                Price = X.Price,
            };

            Saless.Add(new SaleItem(pro, qty, total, salesid, 0.0));


            Product updateproduct = products.Where(x => x.Id == pro.Id).FirstOrDefault();
            updateproduct.Quantity = (updateproduct.Quantity - pro.Quantity);
        lblYN:
            Console.WriteLine("\nDo you want sales another product [ Y / N ] ");
            bool salesss = char.TryParse(Console.ReadLine(), out char newsaless);
            if (!(salesss && char.ToUpper(newsaless) == 'Y' || salesss && char.ToUpper(newsaless) == 'N'))
            {
                Console.Write("\nEnter valid option...      :   ");
                goto lblYN;
            }
            if (char.ToUpper(newsaless) == 'Y')
            {
                goto lblproId;

            }
            Console.WriteLine("Enter Your Payment : ");
            double payment = Convert.ToDouble(Console.ReadLine());


            SaleItem saleItem = Saless.Where(x => x.Salesid == salesid).FirstOrDefault();
            saleItem.payment = payment;
            ViewSales();
            ViewReceipt(salesid);
            Console.ReadLine();

        }

        // View Sales
        public static void ViewSales()
        {

            Console.WriteLine();
            Console.WriteLine("*********** Sales ***********");
            Console.WriteLine();

            DataTable salestable = new DataTable();

            salestable.Columns.Add("SalesId", typeof(int));
            salestable.Columns.Add("ProductId", typeof(int));
            salestable.Columns.Add("Product Name", typeof(string));
            salestable.Columns.Add("Quantity", typeof(int));
            salestable.Columns.Add("Price", typeof(double));

            foreach (var item in Saless)
            {
                var total = (item.item.Price * item.SoldQty);
                salestable.Rows.Add(item.Salesid, item.item.Id, item.item.Name.ToString(), item.SoldQty, total);
            }
            DisplayDataTable(salestable);
            Console.ReadLine();

        }
        // Delete sales
        public static void DeleteSales()
        {
            Console.WriteLine();
            Console.WriteLine("************ Delete Sales ***********");
            Console.WriteLine();
            Console.WriteLine("Enter the Sales id you want to delete");
            int salesId = int.Parse(Console.ReadLine());

            //find sales in list
            var salesToDelete = Saless.FirstOrDefault(p => p.Salesid == salesId);

            if (salesToDelete != null)
            {
                Saless.Remove(salesToDelete);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("product deleted successfully.");
                Console.ForegroundColor = ConsoleColor.White;

                ViewSales();
                Console.ReadLine();
                Console.Clear();
            }
            else
                Console.WriteLine("sales not found.please check the Id.");
        }

        // update sales
        public static void UpdateSales()
        {
        lblbegin:
            Console.WriteLine();
            Console.WriteLine("***********  Update Sales Details *********** ");

            Console.Write("Enter The sales id you want to update ");
            int salesid = int.Parse(Console.ReadLine());

            var list = Saless.Where(x => x.Salesid == salesid).FirstOrDefault();
            Console.WriteLine("The Product is : " + list.item.Name);
            Console.WriteLine("The Product  quantity  : " + list.SoldQty);
            Console.WriteLine("Your Total Payment is  : " + list.subtotal);
            Console.WriteLine();

            Console.WriteLine("Enter The Quantity you want to update :");
            int qty = int.Parse(Console.ReadLine());
            list.SoldQty = qty;

            var aa = products.Where(x => x.Id == list.item.Id).FirstOrDefault();
            double totalbalance = (aa.Price * qty);

            double balancepay = (totalbalance - list.subtotal);

            Console.WriteLine("You new Payment is : " + balancepay);



            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("sales updated successfully.");
            Console.ForegroundColor = ConsoleColor.White;
            // Console.Clear();
            ViewSales();
            Console.ReadLine();
            Sales();


        }
        /// <summary>
        /// 
        /// </summary>
        public static void ViewReceipt(int salesid)
        {
            Console.WriteLine();
            Console.WriteLine("The Sales Id is : " + salesid);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("SIVA SUPER MARKET");
            Console.WriteLine(" Kandy Road \n Kodikamam \n 0771547654");
            Console.WriteLine($"{new string('-', 56)}");
            int max = receipt.Max(x => x.ReceiptId) + 1;
            Console.WriteLine("Receipt Number  : " + max);
            Console.WriteLine("Date            : " + DateTime.Now);

            Console.WriteLine($"{new string('-', 56)}");
            List<SaleItem> saleItems = new List<SaleItem>();

            DataTable receiptTable = new DataTable();
            receiptTable.Columns.Add("Product Name", typeof(string));
            receiptTable.Columns.Add("Product price ", typeof(int));
            receiptTable.Columns.Add("Quantity ", typeof(int));
            receiptTable.Columns.Add("subtotal ", typeof(double));
            int Total = 0;
            double SubTotal = 0.0;
            double totalamount = 0.0;
            double Payment = 0.0;
            foreach (var items in Saless)
            {
                if (items.Salesid == salesid)
                {
                    double unitprice = products.Where(x => x.Id == items.item.Id).Select(x => x.Price).FirstOrDefault();

                    totalamount = unitprice * items.SoldQty;

                    receiptTable.Rows.Add(items.item.Name, unitprice, items.SoldQty, totalamount);
                    var x = Saless.Where(x => x.Salesid == salesid).ToList();
                    Total = x.Sum(x => x.SoldQty);
                    SubTotal = x.Sum(x => x.subtotal);

                }
                saleItems.Add(new SaleItem(items.item, items.SoldQty, SubTotal, salesid, Payment));


                //receipt.Add(new SalesReceipt
                //{
                //    ReceiptId = max,
                //    item2 = saleItems
                //});
                // receiptTable.Rows.Add(items.ReceiptId, items.items1.Id, items.items1.Name.ToString(), items.item2.SoldQty, items.item2.subtotal);
            }
            double paymnett = Saless.Where(x => x.Salesid == salesid).Select(x => x.payment).FirstOrDefault();


            DisplayDataTable(receiptTable);
            Console.WriteLine();
            Console.WriteLine($"{new string('-', 56)}");
            Console.Write($"{"Total",-30}" + Total);
            Console.Write($"{null,14}" + SubTotal);

            Console.WriteLine();
            Console.WriteLine($"{new string('-', 56)}");
            Console.WriteLine($"{"Payment",-45}" + paymnett);
            Console.Write("Balance");
            Console.Write($"{null,38}" + (paymnett - SubTotal));

            Console.WriteLine();
            Console.WriteLine($"{new string('-', 56)}");

            //  Console.WriteLine("Balance" + (SubTotal-totalamount));
            // Console.WriteLine("change");
            // Console.WriteLine($"{new string('-', 56)}");
            Console.ReadLine();
            //int maxid = receipt.Max(z => z.ReceiptId) + 1;
            //Console.WriteLine("Receipt Id  : " + maxid);


        }

        //Stocks
        static void Stocks()
        {
            Console.Clear();
        lblProducts:
            Console.WriteLine("\n- - - - - - - - - - Stocks - - - - - - - - - - ");

            Console.WriteLine("\n        " +
                "[1] View Stocks \n        " +
                "[2] Search Stocks\n        " +
                "[3] MainMenu");
            Console.WriteLine();

        lblStockAdd:
            Console.WriteLine("Enter your choice number ");
            string select = Console.ReadLine();

            switch (select)
            {
                case "1":
                    Console.Clear();
                    ViewStock();
                    goto lblStockAdd;
                    break;


                case "2":
                    Console.Clear();
                    SearchStocks();
                    goto lblStockAdd;
                    break;

                case "3":
                    Console.Clear();
                    MainMenu();
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid choice...!");
                    Console.ForegroundColor = ConsoleColor.White;
                    goto lblStockAdd;
                    break;

            }
        }

        // View Stocks
        public static void ViewStock()
        {

            Console.WriteLine();
            Console.WriteLine("***************** Products in stock ****************");
            Console.WriteLine();

            // Data Table  
            DataTable StockTable = new DataTable();
            StockTable.Columns.Add("stock_ID", typeof(int));
            StockTable.Columns.Add("product_ID", typeof(int));
            StockTable.Columns.Add("Product_Name", typeof(string));
            StockTable.Columns.Add("Product_Price", typeof(double));
            StockTable.Columns.Add("Product_Quantity", typeof(int));

            foreach (var item in stock)
            {
                StockTable.Rows.Add(item.StocksId, item.item4.Id, item.item4.Name, item.item4.Price, item.item4.Quantity);
            }
            DisDataTable(StockTable);

            Console.ReadLine();
            Stocks();
        }

        // View Product in Data Table Format
        public static void DisDataTable(DataTable table)
        {
            foreach (DataColumn column in table.Columns)
            {
                Console.Write($"{column.ColumnName,-15}");
            }

            Console.WriteLine();
            foreach (DataRow row in table.Rows)
            {
                foreach (var item in row.ItemArray)
                {
                    Console.Write($"{item,-15}");
                }
                Console.WriteLine();
            }
        }

        // Search Stocks
        public static void SearchStocks()
        {
            Console.WriteLine();
            Console.WriteLine("********* Search Stocks ***********");
            Console.WriteLine();

            Console.WriteLine("\n        " +
                "[1] Filter By Stocks Id  \n        " +
                "[2] Filter By Product Id  \n        " +
                "[3] Filter By Product Name\n        " +
                "[4] Filter By Price\n        " +
                "[5] Filter By Quantity"
                );

            Console.WriteLine();

            Console.WriteLine("Enter the Choice You Want to Search......");
            string option = Console.ReadLine();
            switch (option)
            {

                case "1": //  Filter By Stock Id
                lblstockid:
                    Console.Write("Enter the Stocks Id : ");
                    int stockID = int.Parse(Console.ReadLine());
                    List<Stocks> StockIdSearch = new List<Stocks>(stock.Where(x => x.StocksId == stockID));
                    if (StockIdSearch.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("This Stock Id Not found");
                        Console.ForegroundColor = ConsoleColor.White;
                        goto lblstockid;
                    }

                    FiltersViewDataTable(StockIdSearch);
                    break;
                case "2": //  Filter By Product Id
                lblproductid:
                    Console.Write("Enter the Product Id : ");
                    int productID = int.Parse(Console.ReadLine());
                    List<Stocks> productIdSearch = new List<Stocks>(stock.Where(x => x.item4.Id == productID));
                    if (productIdSearch.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("This Product Id Not found");
                        Console.ForegroundColor = ConsoleColor.White;
                        goto lblproductid;
                    }
                    FiltersViewDataTable(productIdSearch);
                    break;
                case "3": // Filter By Product Name  
                lblproduct:
                    Console.Write("Enter the Product Name : ");
                    string name = Console.ReadLine();
                    StockIdSearch = new List<Stocks>(stock.Where(x => x.item4.Name == name));
                    if (StockIdSearch.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("This Product Not found");
                        Console.ForegroundColor = ConsoleColor.White;
                        goto lblproduct;
                    }
                    FiltersViewDataTable(StockIdSearch);
                    break;

                case "4": //  Filter By Price
                lblpri:
                    Console.Write("Enter the Product  Price : ");
                    double price = double.Parse(Console.ReadLine());
                    StockIdSearch = new List<Stocks>(stock.Where(x => x.item4.Price == price));
                    if (StockIdSearch.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Not Found Products");
                        Console.ForegroundColor = ConsoleColor.White;
                        goto lblpri;
                    }
                    FiltersViewDataTable(StockIdSearch);
                    break;

                case "5": // Filter By Quantity
                lblqtt:
                    Console.Write("Enter the Product Quantity : ");
                    int Quantity = int.Parse(Console.ReadLine());
                    StockIdSearch = new List<Stocks>(stock.Where(x => x.item4.Quantity == Quantity));
                    if (StockIdSearch.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("This Product Not found");
                        Console.ForegroundColor = ConsoleColor.White;
                        goto lblqtt;
                    }
                    FiltersViewDataTable(StockIdSearch);
                    break;

                default:
                    Console.WriteLine("Invalid Choice");
                    SearchStocks();
                    break;


            }
        }

        public static void FiltersViewDataTable(List<Stocks> stock)
        {

            Console.WriteLine();
            // Data Table 
            DataTable StockTable = new DataTable();
            StockTable.Columns.Add("Stock_ID", typeof(int));
            StockTable.Columns.Add("Product_ID", typeof(int));
            StockTable.Columns.Add("Product_Name", typeof(string));
            StockTable.Columns.Add("Product_Price", typeof(double));
            StockTable.Columns.Add("Product_Quantity", typeof(int));


            foreach (var item in stock)
            {
                StockTable.Rows.Add(item.StocksId, item.item4.Id, item.item4.Name, item.item4.Price, item.item4.Quantity);
            }

            DisplayDataTable(StockTable);


            Console.Write(" \n Do you want to Filter Any Option [Y / N] :  ");
            string option = Console.ReadLine();
            if (option == "Y" || option == "y")
            {
                Console.Clear();
                SearchStocks();
            }
            else if (option == "N" || option == "n")
            {
                Console.Clear();
                Stocks();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid Option ");
                Console.ForegroundColor = ConsoleColor.White;
                SearchStocks();



            }
        }



        // view Receipt
        public static void ViewReceiptforSales()
        {
            lblrecId:
            Console.WriteLine("Enter The Receipt id you want to view :" );
            int id = int.Parse(Console.ReadLine());


            Console.WriteLine();
            Console.WriteLine("$$$$$$$$ View Receipt $$$$$$$$");
            Console.WriteLine();

            int recid = 1;
            int salesid = receipt.Select(x => x.item2.Salesid).FirstOrDefault();
            Console.WriteLine(" Sales Id is : " + salesid);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("SIVA SUPER MARKET");
            Console.WriteLine(" Kandy Road \n Kodikamam \n 0771547654");
            Console.WriteLine($"{new string('-', 56)}");
            // int max = receipt.Max(x => x.ReceiptId) + 1; 
            Console.WriteLine("Receipt Number  : " + 1);
            Console.WriteLine("Date            : " + DateTime.Now);

            Console.WriteLine($"{new string('-', 56)}");
            List<SaleItem> saleItems = new List<SaleItem>();

            DataTable receiptTable = new DataTable();
            receiptTable.Columns.Add("Product Name", typeof(string));
            receiptTable.Columns.Add("Product price ", typeof(int));
            receiptTable.Columns.Add("Quantity ", typeof(int));
            receiptTable.Columns.Add("subtotal ", typeof(double));


            int Total = 0;
            double SubTotal = 0.0;
            double totalamount = 0.0;
            double Payment = 0.0;
            foreach (var items in receipt)
            {
                if (items.ReceiptId == recid)
                {
                    //100
                    double unitprice = receipt.Where(x => x.ReceiptId == recid).Select(x => x.item2.subtotal).FirstOrDefault();

                    //200
                    totalamount = unitprice * items.item2.SoldQty;

                    receiptTable.Rows.Add(items.item2.item.Name, items.item2.subtotal, items.item2.SoldQty, totalamount);
                    var totalqty = receipt.Where(x => x.ReceiptId == recid).ToList();
                    Total = totalqty.Sum(x => x.item2.SoldQty);
                    SubTotal = totalqty.Sum(x => x.item2.subtotal);

                }

            }
            double paymnett = Saless.Where(x => x.Salesid == salesid).Select(x => x.payment).FirstOrDefault();

            DisplayDataTable(receiptTable);

            Console.WriteLine();
            Console.WriteLine($"{new string('-', 56)}");
            Console.Write($"{"Total",-30}" + Total);
            Console.Write($"{null,14}" + totalamount);

            Console.WriteLine();
            Console.WriteLine($"{new string('-', 56)}");
            Console.WriteLine($"{"Payment",-45}" + paymnett);
            Console.Write("Balance");
            Console.Write($"{null,38}" + (paymnett - totalamount));

            Console.WriteLine();
            Console.WriteLine($"{new string('-', 56)}");
            Console.ReadLine();

        lblre:
            Console.WriteLine("\nDo you want view another receipt [ Y / N ] ");
            bool salesss = char.TryParse(Console.ReadLine(), out char newsaless);
            if (!(salesss && char.ToUpper(newsaless) == 'Y' || salesss && char.ToUpper(newsaless) == 'N'))
            {
                Console.Write("\nEnter valid option...      :   ");
                goto lblre;
            }
            if (char.ToUpper(newsaless) == 'Y')
            {
                goto lblrecId;

            }
            else
            {
                Sales();
            }

        }

    }


}






