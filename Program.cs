

using System;
using System.Collections.Generic;
using System.Linq;

namespace SalesAnalytics
{
    public class Program
    {
        public static void Main(string[] args)
        {
            List<Order> orders = new List<Order>
            {
                new Order
                {
                    OrderId = 101,
                    CustomerName = "Anbu",
                    Category = "Electronics",
                    TotalAmount = 1200.00m,
                    IsDelivered = true
                },
                new Order
                {
                    OrderId = 102,
                    CustomerName = "Babu",
                    Category = "Books",
                    TotalAmount = 45.50m,
                    IsDelivered = true
                },
                new Order
                {
                    OrderId = 103,
                    CustomerName = "Chitra",
                    Category = "Clothing",
                    TotalAmount = 150.00m,
                    IsDelivered = false
                },
                new Order
                {
                    OrderId = 104,
                    CustomerName = "Riyaz",
                    Category = "Electronics",
                    TotalAmount = 350.00m,
                    IsDelivered = true
                },
                new Order
                {
                    OrderId = 105,
                    CustomerName = "David",
                    Category = "Electronics",
                    TotalAmount = 800.00m,
                    IsDelivered = false
                },
                new Order
                {
                    OrderId = 106,
                    CustomerName = "Bavani",
                    Category = "Clothing",
                    TotalAmount = 90.00m,
                    IsDelivered = true
                }
            };

            Console.WriteLine("================================");
            Console.WriteLine(" E-Commerce Sales Analytics");
            Console.WriteLine("================================");

            // 1. Delivered Orders
            Console.WriteLine("\n1. Delivered Orders");

            var deliveredOrders = orders
                .Where(o => o.IsDelivered)
                .Select(o => $"{o.OrderId} - {o.CustomerName}");

            Console.WriteLine(
                string.Join(Environment.NewLine, deliveredOrders)
            );

            // 2. Pending Orders
            Console.WriteLine("\n2. Pending Orders");

            var pendingOrders = orders
                .Where(o => !o.IsDelivered)
                .Select(o => $"{o.OrderId} - {o.CustomerName}");

            Console.WriteLine(
                string.Join(Environment.NewLine, pendingOrders)
            );

            // 3. High Value Orders
            Console.WriteLine("\n3. Orders Above Rs. 500");

            var highValueOrders = orders
                .Where(o => o.TotalAmount > 500)
                .Select(o =>
                    $"{o.CustomerName} - Rs. {o.TotalAmount:F2}");

            Console.WriteLine(
                string.Join(Environment.NewLine, highValueOrders)
            );

            // 4. Total Order Value
            decimal totalSales = orders.Sum(o => o.TotalAmount);

            Console.WriteLine(
                $"\n4. Total Order Value: Rs. {totalSales:F2}"
            );

            // 5. Delivered Order Revenue
            decimal deliveredRevenue = orders
                .Where(o => o.IsDelivered)
                .Sum(o => o.TotalAmount);

            Console.WriteLine(
                $"\n5. Delivered Order Revenue: Rs. {deliveredRevenue:F2}"
            );

            // 6. Category-wise Sales
            Console.WriteLine("\n6. Category-wise Sales");

            var categorySales = orders
                .GroupBy(o => o.Category)
                .Select(g =>
                    $"{g.Key}: Rs. {g.Sum(o => o.TotalAmount):F2}");

            Console.WriteLine(
                string.Join(Environment.NewLine, categorySales)
            );

            // 7. Orders Sorted by Amount
            Console.WriteLine("\n7. Orders Sorted by Amount");

            var sortedOrders = orders
                .OrderByDescending(o => o.TotalAmount)
                .Select(o =>
                    $"{o.CustomerName} - Rs. {o.TotalAmount:F2}");

            Console.WriteLine(
                string.Join(Environment.NewLine, sortedOrders)
            );

            // 8. Average Order Amount
            decimal averageAmount = orders
                .Average(o => o.TotalAmount);

            Console.WriteLine(
                $"\n8. Average Order Amount: Rs. {averageAmount:F2}"
            );

            // 9. Highest Value Order
            var highestOrder = orders
                .OrderByDescending(o => o.TotalAmount)
                .First();

            Console.WriteLine(
                $"\n9. Highest Order: {highestOrder.CustomerName}" +
                $" - Rs. {highestOrder.TotalAmount:F2}"
            );

            // 10. Order Summary
            Console.WriteLine("\n10. Order Summary");

            Console.WriteLine(
                $"Total Orders: {orders.Count()}"
            );

            Console.WriteLine(
                $"Delivered Orders: {orders.Count(o => o.IsDelivered)}"
            );

            Console.WriteLine(
                $"Pending Orders: {orders.Count(o => !o.IsDelivered)}"
            );

            Console.WriteLine("\n================================");
            Console.WriteLine("Analytics completed successfully.");
            Console.WriteLine("================================");
        }
    }
}
