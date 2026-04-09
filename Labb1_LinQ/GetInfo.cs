using Labb1_LinQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Labb1_LinQ
{
    internal class GetInfo
    {
        //Hämta alla produkter i kategorin "Electronics" och sortera dem efter pris (högst först)

        public static void ProductsInElectronics()
        {

            using (var ctx = new WebshopContext())
            {
                var productsInElectronics = ctx.Products
                    .Where(p => p.Category.Name == "Electronics")
                    .OrderByDescending(p => p.Price)
                    .Select(p => new
                    {
                        p.Name,
                        p.Price
                    });

                Console.WriteLine("\nProdukter i kategorin elektronik (ordnat efter pris):");
                foreach (var product in productsInElectronics)
                {
                    Console.WriteLine($"{product.Name} - {product.Price} kr.");
                }
            }
        }

        public static void StockQuantityUnderTen()
        {
            //Lista alla leverantörer som har produkter med ett lagersaldo under 10 enheter

            using (var ctx = new WebshopContext())
            {
                var suppliersWithLowStock = ctx.Products
                    .Where(p => p.StockQuantity < 10)
                    .GroupBy(p => p.Supplier)
                    .Select(g => new
                    {
                        g.Key.Name,
                        Products = g.Select(l => new
                        {
                            l.Name,
                            l.StockQuantity
                        })
                    });


                Console.WriteLine("\nLeverantörer med lagersaldo under 10 stycken:");
                foreach (var supplier in suppliersWithLowStock)
                {
                    Console.WriteLine($"\nLeverantör: {supplier.Name}");
                    foreach (var product in supplier.Products)
                    {
                        Console.WriteLine($"{product.Name}, i lager: {product.StockQuantity} stycken.");
                    }
                }
            }
        }
        public static void TotalAmountLastMonth()
        {
            //Beräkna det totala ordervärdet för alla ordrar gjorda under den senaste månaden
            using (var ctx = new WebshopContext())
            {
                var totalAmountLastMonth = ctx.Orders
                    .Where(o => o.Date >= DateTime.Now.AddMonths(-1))
                    .Sum(o => o.TotalAmount);


                Console.WriteLine($"\nDet totala ordervärdet för förra månaden: {totalAmountLastMonth} kr.");
                    
            }
        }

        public static void MostSoldProducts()
        {
            //Hitta de 3 mest sålda produkterna baserat på OrderDetail-data
            using (var ctx = new WebshopContext())
            {
                var MostSoldProducts = ctx.OrderDetails
                    .GroupBy(o => o.Product.Name)
                    .Select(p => new
                    {
                        ProductName = p.Key,
                        TotalSold = p.Sum(o => o.Quantity)

                    })
                    .OrderByDescending(t => t.TotalSold)
                    .Take(3);

                Console.WriteLine("\nDe 3 mest sålda produkterna:");
                foreach (var products in MostSoldProducts)
                {
                    Console.WriteLine($"{products.ProductName} - {products.TotalSold} stycken.");
                }
            }
        }

        public static void AllCategories()
        {
            //Lista alla kategorier och antalet produkter i varje kategori

            using (var ctx = new WebshopContext())
            {
                var allCategories = ctx.Categories
                    .Select(c => new
                    {
                        c.Name,
                        ProductAmount = c.Products.Count()
                    });

                Console.WriteLine("\nAlla kategorier och antalet olika produkter i varje kategori:");
                foreach (var category in allCategories)
                {
                    Console.WriteLine($"{category.Name}, antalet olika produkter: {category.ProductAmount} stycken.");
                }
            }
        }

        public static void ExpensiveOrders()
        {
            //Hämta alla ordrar med tillhörande kunduppgifter och orderdetaljer där totalbeloppet överstiger 1000 kr
            using (var ctx = new WebshopContext())
            {

                var expensiveOrders = ctx.Orders
                    .Where(o => o.TotalAmount >= 1000)
                    .Select(o => new
                    {
                        o.Customer.Name,
                        o.Customer.Adress,
                        o.Customer.Phone,
                        o.Customer.Email,
                        o.Status,
                        o.Date,
                        o.TotalAmount,
                        Items = o.OrderDetails.Select(od => new
                        {
                            od.Product.Name,
                            od.Quantity,
                            od.UnitPrice
                        })
                    });

                Console.WriteLine("\nOrdrar som överstiger 1000kr:");
                foreach (var order in expensiveOrders) 
                {
                    Console.WriteLine($"\nKund: {order.Name}" +
                        $"\nAdress: {order.Adress}" +
                        $"\nEmail och telefonnummer: {order.Email} - {order.Phone}" +
                        $"\nTotal kostnad: {order.TotalAmount} kr" +
                        $"\nOrderns status: {order.Status} - Beställd: {order.Date:yyyy-MM-dd}" +
                        $"\n Beställda varor:");
                    foreach (var item in order.Items)
                    {
                        Console.WriteLine($"{item.Quantity} st {item.Name} - {item.UnitPrice} kr");
                    }
                }
            }
        }
    }
}
