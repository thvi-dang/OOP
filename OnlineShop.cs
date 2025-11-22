using ConsoleApplication3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace ConsoleApp2
{
    internal class OnlineShop
    {
        public List<Product> Products = new List<Product>();
        public List<Order> Orders = new List<Order>();
        public void AddProduct(Product p)
        {
            foreach (var e in Products)
            {
                if (e.StockQuantity < 0)
                {
                    Console.WriteLine("Het hang");
                    return;
                }
            }
            Products.Add(p);
        }
        public bool PlaceOrder(Order order)
        {
            foreach (var i in Products)
            {
                if (i.StockQuantity < 0)
                {
                    return false;
                }
            }
            return true;
        }
        public Order FindOrderById(string id)
        {
            foreach (var e in Orders)
            {
                if (e.OrderId == id)
                {
                    return e;
                }
            }
            return null;
        }
        public double CalculateRevenue(DateTime from, DateTime to)
        {
            double Total = 0;
            foreach (var e in Orders)
            {
                if (e.OrderDate >= from && e.OrderDate <= to)
                {
                    Total += e.CalculateTotal();
                }
            }
            return Total;
        }
        //public List<Product> GetBestSellingProducts(int topCount)
        //{
        //    Dictionary<string, int> productSales = new Dictionary<string, int>();

        //    for (int i = 0; i < Orders.Count; i++)
        //    {
        //        Order o = Orders[i];
        //        for (int j = 0; j < o.Items.Count; j++)
        //        {
        //            OrderItem item = o.Items[j];
        //            if (!productSales.ContainsKey(item.Item.ProductId))
        //                productSales[item.Item.ProductId] += item.Quantity;
        //            else productSales[item.Item.ProductId] = 0;
        //        }

        //    }
        //    List<Product> sorted = new List<Product>();
        //    for (int i = 0;i < Orders.Count; i++)
        //    {
        //        for (int j = 0; i < Orders.Count - 1; j++)
        //        {

        //        }
        //    }


        //}
        public Dictionary<string, double> RevenueByCategory()
        {
            Dictionary<string, double> dict = new Dictionary<string, double>();
            dict["Laptop"] = 0;
            dict["Smartphone"] = 0;
            foreach (var i in Orders)
            {
                foreach (var item in i.Items)
                {
                    if (item.Item is Laptop)
                    {
                        dict["Laptop"] += i.CalculateTotal();

                    }
                    else if (item.Item is Smartphone)
                    {
                        dict["Smartphone"] += i.CalculateTotal();
                    }

                }
            }
            return dict;
        }
        public List<Order> GetOrdersByCustomerName(string name) 
        {
            List<Order> result = new List<Order>();
            for (int i = 0; i < Orders.Count; i++)
            {

            } 
        }
    
    }

    
}

