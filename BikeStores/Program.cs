using BikeStores.Data;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace BikeStores
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AppDbContext db = new();

            do
            {
                ShowMenu();

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": ListAllCustomers(db); break;
                    case "2": OrdersByStaff(db); break;
                    case "3": ProductsByCategory(db); break;
                    case "4": OrdersPerStore(db); break;
                    case "5": OrdersNotShipped(db); break;
                    case "6": CustomersWithOrderCount(db); break;
                    case "7": ProductsNeverOrdered(db); break;
                    case "8": LowStockProducts(db); break;
                    case "9": FirstProduct(db); break;
                    case "10": ProductsByModelYear(db); break;
                    case "11": ProductsWithOrderCount(db); break;
                    case "12": CountProductsInCategory(db); break;
                    case "13": AverageListPrice(db); break;
                    case "14": ProductById(db); break;
                    case "15": ProductsOrderedInBulk(db); break;
                    case "16": StaffOrderCounts(db); break;
                    case "17": ActiveStaff(db); break;
                    case "18": ProductsWithBrandCategory(db); break;
                    case "19": CompletedOrders(db); break;
                    case "20": ProductsTotalSold(db); break;
                    case "21": Console.WriteLine("Exiting"); return;
                    default: Console.WriteLine("Invalid option, Select an option"); break;
                }
            } while (true);
        }
        static void ShowMenu()
        {
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║           Bike Stores Management System          ║");
            Console.WriteLine("╠══════════════════════════════════════════════════╣");
            Console.WriteLine("║  1.  List all customers with email               ║");
            Console.WriteLine("║  2.  Orders processed by staff_id = 3            ║");
            Console.WriteLine("║  3.  Products in 'Mountain Bikes' category       ║");
            Console.WriteLine("║  4.  Total orders per store                      ║");
            Console.WriteLine("║  5.  Orders not shipped yet                      ║");
            Console.WriteLine("║  6.  Customers with order count                  ║");
            Console.WriteLine("║  7.  Products never ordered                      ║");
            Console.WriteLine("║  8.  Products with quantity < 5 in stock         ║");
            Console.WriteLine("║  9.  First product in table                      ║");
            Console.WriteLine("║  10. Products by model year                      ║");
            Console.WriteLine("║  11. Products with number of orders              ║");
            Console.WriteLine("║  12. Count products in category                  ║");
            Console.WriteLine("║  13. Average list price of products              ║");
            Console.WriteLine("║  14. Product by ID                               ║");
            Console.WriteLine("║  15. Products ordered with quantity > 3          ║");
            Console.WriteLine("║  16. Staff members with order counts             ║");
            Console.WriteLine("║  17. Active staff members with phones            ║");
            Console.WriteLine("║  18. Products with brand and category            ║");
            Console.WriteLine("║  19. Completed orders                            ║");
            Console.WriteLine("║  20. Products with total quantity sold           ║");
            Console.WriteLine("║  21. Exit                                        ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
            Console.Write("Select an option: ");
        }

        // 1. List all customers' first and last names along with their email addresses
        static void ListAllCustomers(AppDbContext db)
        {
            Console.WriteLine("\n=== All Customers ===");
            var customers = db.Customers
                .Select(c => new { c.FirstName, c.LastName, c.Email })
                .ToList();

            PrintOut(customers);
            Console.WriteLine($"\nTotal: {customers.Count} customers");
        }

        // 2. Retrieve all orders processed by a specific staff member (e.g., staff_id = 3)
        static void OrdersByStaff(AppDbContext db)
        {
            Console.WriteLine("\n=== Orders Processed by Staff ID = 3 ===");
            var orders = db.Orders
                .Where(o => o.StaffId == 3)
                .Include(o => o.Customer)
                .Include(o => o.Store)
                .Select(o => new
                {
                    OrderId = o.OrderId,
                    Customer = o.Customer.FirstName + " " + o.Customer.LastName,
                    Store = o.Store.StoreName,
                    o.OrderDate,
                    o.OrderStatus
                })
                .ToList();

            PrintOut(orders);
            Console.WriteLine($"\nTotal: {orders.Count} orders");
        }

        // 3. Get all products that belong to a category named "Mountain Bikes"
        static void ProductsByCategory(AppDbContext db)
        {
            Console.WriteLine("\n=== Products in 'Mountain Bikes' Category ===");
            var products = db.Products
                .Where(p => p.Category.CategoryName == "Mountain Bikes")
                .Include(p => p.Brand)
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    Brand = p.Brand.BrandName,
                    p.ListPrice,
                    p.ModelYear
                })
                .ToList();

            PrintOut(products);
            Console.WriteLine($"\nTotal: {products.Count} products");
        }

        // 4. Count the total number of orders per store
        static void OrdersPerStore(AppDbContext db)
        {
            Console.WriteLine("\n=== Total Orders Per Store ===");
            var ordersPerStore = db.Orders
                .Include(o => o.Store)
                .GroupBy(o => o.StoreId)
                .Select(g => new
                {
                    StoreId = g.Key,
                    StoreName = g.First().Store.StoreName,
                    OrderCount = g.Count()
                })
                .OrderByDescending(x => x.OrderCount)
                .ToList();

            PrintOut(ordersPerStore);
        }

        // 5. List all orders that have not been shipped yet (shipped_date is null)
        static void OrdersNotShipped(AppDbContext db)
        {
            Console.WriteLine("\n=== Orders Not Shipped Yet ===");
            var notShippedOrders = db.Orders
                .Where(o => o.ShippedDate == null)
                .Include(o => o.Customer)
                .Select(o => new
                {
                    OrderId = o.OrderId,
                    Customer = o.Customer.FirstName + " " + o.Customer.LastName,
                    o.OrderDate,
                    o.OrderStatus,
                    o.RequiredDate
                })
                .ToList();

            PrintOut(notShippedOrders);
            Console.WriteLine($"\nTotal: {notShippedOrders.Count} orders pending shipment");
        }

        // 6. Display each customer's full name and the number of orders they have placed
        static void CustomersWithOrderCount(AppDbContext db)
        {
            Console.WriteLine("\n=== Customers with Order Count ===");
            var customerOrders = db.Customers
                .Select(c => new
                {
                    FullName = c.FirstName + " " + c.LastName,
                    c.Email,
                    OrderCount = c.Orders.Count()
                })
                .OrderByDescending(c => c.OrderCount)
                .ToList();

            PrintOut(customerOrders);
        }

        // 7. List all products that have never been ordered (not found in order_items)
        static void ProductsNeverOrdered(AppDbContext db)
        {
            Console.WriteLine("\n=== Products Never Ordered ===");
            var neverOrderedProducts = db.Products
                .Where(p => !db.OrderItems.Any(oi => oi.ProductId == p.ProductId))
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.ListPrice,
                    Category = p.Category.CategoryName
                })
                .ToList();

            PrintOut(neverOrderedProducts);
            Console.WriteLine($"\nTotal: {neverOrderedProducts.Count} products never ordered");
        }

        // 8. Display products that have a quantity of less than 5 in any store stock
        static void LowStockProducts(AppDbContext db)
        {
            Console.WriteLine("\n=== Products with Low Stock (< 5) ===");
            var lowStockProducts = db.Stocks
                .Where(s => s.Quantity < 5)
                .Include(s => s.Product)
                .Include(s => s.Store)
                .Select(s => new
                {
                    Product = s.Product.ProductName,
                    Store = s.Store.StoreName,
                    s.Quantity
                })
                .OrderBy(s => s.Quantity)
                .ToList();

            PrintOut(lowStockProducts);
            Console.WriteLine($"\nTotal: {lowStockProducts.Count} low stock items");
        }

        // 9. Retrieve the first product from the products table
        static void FirstProduct(AppDbContext db)
        {
            Console.WriteLine("\n=== First Product in Database ===");
            var firstProduct = db.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .FirstOrDefault();

            if (firstProduct != null)
            {
                Console.WriteLine($"ID: {firstProduct.ProductId}");
                Console.WriteLine($"Name: {firstProduct.ProductName}");
                Console.WriteLine($"Brand: {firstProduct.Brand?.BrandName}");
                Console.WriteLine($"Category: {firstProduct.Category?.CategoryName}");
                Console.WriteLine($"Price: {firstProduct.ListPrice:C}");
                Console.WriteLine($"Model Year: {firstProduct.ModelYear}");
            }
            else
            {
                Console.WriteLine("No products found.");
            }
        }

        // 10. Retrieve all products from the products table with a certain model year
        static void ProductsByModelYear(AppDbContext db)
        {
            Console.Write("Enter model year: ");
            if (int.TryParse(Console.ReadLine(), out int year))
            {
                Console.WriteLine($"\n=== Products from Model Year {year} ===");
                var productsByYear = db.Products
                    .Where(p => p.ModelYear == year)
                    .Include(p => p.Brand)
                    .Select(p => new
                    {
                        p.ProductId,
                        p.ProductName,
                        Brand = p.Brand.BrandName,
                        p.ListPrice
                    })
                    .ToList();

                PrintOut(productsByYear);
                Console.WriteLine($"\nTotal: {productsByYear.Count} products from {year}");
            }
            else
            {
                Console.WriteLine("Invalid year entered.");
            }
        }

        // 11. Display each product with the number of times it was ordered
        static void ProductsWithOrderCount(AppDbContext db)
        {
            Console.WriteLine("\n=== Products with Order Count ===");
            var productOrderCounts = db.Products
                .Select(p => new
                {
                    p.ProductName,
                    OrderCount = p.OrderItems.Count(),
                    TotalSold = p.OrderItems.Sum(oi => oi.Quantity)
                })
                .OrderByDescending(p => p.OrderCount)
                .ToList();

            PrintOut(productOrderCounts);
        }

        // 12. Count the number of products in a specific category
        static void CountProductsInCategory(AppDbContext db)
        {
            Console.Write("Enter category name: ");
            string? categoryName = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(categoryName))
            {
                var productCount = db.Products
                    .Count(p => p.Category.CategoryName == categoryName);

                Console.WriteLine($"\n=== Product Count in '{categoryName}' Category ===");
                Console.WriteLine($"Total Products: {productCount}");
            }
            else
            {
                Console.WriteLine("Invalid category name.");
            }
        }

        // 13. Calculate the average list price of products
        static void AverageListPrice(AppDbContext db)
        {
            Console.WriteLine("\n=== Average List Price ===");
            var avgPrice = db.Products
                .Average(p => p.ListPrice);

            Console.WriteLine($"Average Price: {avgPrice:C}");

            // Also show min and max
            var minPrice = db.Products.Min(p => p.ListPrice);
            var maxPrice = db.Products.Max(p => p.ListPrice);
            Console.WriteLine($"Minimum Price: {minPrice:C}");
            Console.WriteLine($"Maximum Price: {maxPrice:C}");
        }

        // 14. Retrieve a specific product from the products table by ID
        static void ProductById(AppDbContext db)
        {
            Console.Write("Enter Product ID: ");
            if (int.TryParse(Console.ReadLine(), out int productId))
            {
                Console.WriteLine($"\n=== Product with ID {productId} ===");
                var product = db.Products
                    .Include(p => p.Brand)
                    .Include(p => p.Category)
                    .FirstOrDefault(p => p.ProductId == productId);

                if (product != null)
                {
                    Console.WriteLine($"Name: {product.ProductName}");
                    Console.WriteLine($"Brand: {product.Brand?.BrandName}");
                    Console.WriteLine($"Category: {product.Category?.CategoryName}");
                    Console.WriteLine($"Price: {product.ListPrice:C}");
                    Console.WriteLine($"Model Year: {product.ModelYear}");

                    // Check stock
                    var stock = db.Stocks
                        .Where(s => s.ProductId == productId)
                        .Include(s => s.Store)
                        .ToList();

                    if (stock.Any())
                    {
                        Console.WriteLine("\nStock Levels:");
                        foreach (var s in stock)
                        {
                            Console.WriteLine($"  {s.Store.StoreName}: {s.Quantity} units");
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"Product with ID {productId} not found.");
                }
            }
            else
            {
                Console.WriteLine("Invalid Product ID.");
            }
        }

        // 15. List all products that were ordered with a quantity greater than 3 in any order
        static void ProductsOrderedInBulk(AppDbContext db)
        {
            Console.WriteLine("\n=== Products Ordered with Quantity > 3 ===");
            var popularProducts = db.OrderItems
                .Where(oi => oi.Quantity > 3)
                .Include(oi => oi.Product)
                .Select(oi => new
                {
                    Product = oi.Product.ProductName,
                    MaxQuantity = db.OrderItems
                        .Where(x => x.ProductId == oi.ProductId)
                        .Max(x => x.Quantity),
                    TimesOrdered = db.OrderItems
                        .Count(x => x.ProductId == oi.ProductId && x.Quantity > 3)
                })
                .Distinct()
                .OrderByDescending(p => p.MaxQuantity)
                .ToList();

            PrintOut(popularProducts);
            Console.WriteLine($"\nTotal: {popularProducts.Count} products ordered in bulk");
        }

        // 16. Display each staff member’s name and how many orders they processed
        static void StaffOrderCounts(AppDbContext db)
        {
            Console.WriteLine("\n=== Staff Members with Order Counts ===");
            var staffOrders = db.Staffs
                .Select(s => new
                {
                    FullName = s.FirstName + " " + s.LastName,
                    s.Email,
                    s.Phone,
                    OrderCount = s.Orders.Count()
                })
                .OrderByDescending(s => s.OrderCount)
                .ToList();

            PrintOut(staffOrders);
        }

        // 17. List active staff members only (active = true) along with their phone numbers
        static void ActiveStaff(AppDbContext db)
        {
            Console.WriteLine("\n=== Active Staff Members ===");
            var activeStaff = db.Staffs
                .Where(s => s.Active == 1)
                .Include(s => s.Store)
                .Select(s => new
                {
                    FullName = s.FirstName + " " + s.LastName,
                    s.Email,
                    s.Phone,
                    Store = s.Store.StoreName,
                    s.ManagerId
                })
                .ToList();

            PrintOut(activeStaff);
            Console.WriteLine($"\nTotal: {activeStaff.Count} active staff members");
        }

        // 18. List all products with their brand name and category name
        static void ProductsWithBrandCategory(AppDbContext db)
        {
            Console.WriteLine("\n=== Products with Brand and Category ===");
            var productDetails = db.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Select(p => new
                {
                    p.ProductName,
                    Brand = p.Brand.BrandName,
                    Category = p.Category.CategoryName,
                    p.ListPrice,
                    p.ModelYear
                })
                .Take(50) // Limit for display
                .ToList();

            PrintOut(productDetails);
            Console.WriteLine($"\nShowing {productDetails.Count} of {db.Products.Count()} total products");
        }

        // 19. Retrieve orders that are completed
        static void CompletedOrders(AppDbContext db)
        {
            Console.WriteLine("\n=== Completed Orders ===");
            var completedOrders = db.Orders
                .Where(o => o.OrderStatus == 4)
                .Include(o => o.Customer)
                .Include(o => o.Store)
                .Select(o => new
                {
                    OrderId = o.OrderId,
                    Customer = o.Customer.FirstName + " " + o.Customer.LastName,
                    Store = o.Store.StoreName,
                    o.OrderDate,
                    o.ShippedDate,
                    o.RequiredDate
                })
                .OrderByDescending(o => o.ShippedDate)
                .Take(30) // Limit for display
                .ToList();

            PrintOut(completedOrders);
            Console.WriteLine($"\nTotal Completed Orders: {db.Orders.Count(o => o.OrderStatus == 4)}");
        }

        // 20. List each product with the total quantity sold (sum of quantity from order_items)
        static void ProductsTotalSold(AppDbContext db)
        {
            Console.WriteLine("\n=== Products with Total Quantity Sold ===");
            var productSales = db.Products
                .Select(p => new
                {
                    p.ProductName,
                    TotalSold = p.OrderItems.Sum(oi => oi.Quantity),
                    TimesOrdered = p.OrderItems.Count(),
                    TotalRevenue = p.OrderItems.Sum(oi => oi.Quantity * oi.ListPrice)
                })
                .Where(p => p.TotalSold > 0)
                .OrderByDescending(p => p.TotalSold)
                .Take(30) // Limit for display
                .ToList();

            PrintOut(productSales);

            var totalRevenue = productSales.Sum(p => p.TotalRevenue);
            Console.WriteLine($"\nTotal Revenue (Top {productSales.Count}): {totalRevenue:C}");
        }

        private static void PrintOut<T>(IEnumerable<T> items)
        {
            if (!items.Any())
            {
                string message = "No data found.";
                int width = Math.Max(message.Length + 4, 50);

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("╔" + new string('═', width - 2) + "╗");
                Console.WriteLine("║ " + message.PadRight(width - 3) + "║");
                Console.WriteLine("╚" + new string('═', width - 2) + "╝");
                Console.ResetColor();
                return;
            }

            var properties = typeof(T).GetProperties();
            int columnCount = properties.Length;

            // Calculate column widths
            int[] columnWidths = new int[columnCount];
            for (int i = 0; i < columnCount; i++)
            {
                columnWidths[i] = Math.Max(properties[i].Name.Length, 15); // Minimum width 15
            }

            // Adjust widths based on data
            foreach (var item in items)
            {
                for (int i = 0; i < columnCount; i++)
                {
                    var value = properties[i].GetValue(item)?.ToString() ?? "";
                    columnWidths[i] = Math.Max(columnWidths[i], value.Length + 2);
                }
            }

            int tableWidth = columnWidths.Sum() + columnCount + 3; // +3 for borders and spacing

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("┌" + new string('─', tableWidth - 2) + "┐");
            Console.ResetColor();

            // Print headers
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("│ ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            for (int i = 0; i < columnCount; i++)
            {
                Console.Write(properties[i].Name.PadRight(columnWidths[i]));
                Console.ForegroundColor = ConsoleColor.DarkGray;
                if (i < columnCount - 1) Console.Write(" │ ");
                Console.ForegroundColor = ConsoleColor.Yellow;
            }
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(" │");
            Console.ResetColor();

            // Print header separator
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("├");
            for (int i = 0; i < columnCount; i++)
            {
                Console.Write(new string('─', columnWidths[i] + 2));
                if (i < columnCount - 1) Console.Write("┼");
            }
            Console.WriteLine("┤");
            Console.ResetColor();

            // Print data rows
            int rowCount = 0;
            foreach (var item in items)
            {
                // Left border
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("│ ");

                for (int i = 0; i < columnCount; i++)
                {
                    // Set data color based on row
                    Console.ForegroundColor = (rowCount % 2 == 0) ? ConsoleColor.White : ConsoleColor.Gray;

                    var value = properties[i].GetValue(item)?.ToString() ?? "";

                    // Format numbers with commas and currency
                    if (decimal.TryParse(value, out decimal decValue))
                    {
                        if (properties[i].Name.ToLower().Contains("price"))
                            value = $"${decValue:N2}";
                        else if (properties[i].Name.ToLower().Contains("id") ||
                                 properties[i].Name.ToLower().Contains("count") ||
                                 properties[i].Name.ToLower().Contains("quantity"))
                            value = decValue.ToString("N0");
                        else
                            value = decValue.ToString("N2");
                    }

                    Console.Write(value.PadRight(columnWidths[i]));

                    // Set border color for column separator
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    if (i < columnCount - 1)
                    {
                        Console.Write(" │ ");
                    }
                }

                // Right border
                Console.WriteLine(" │");
                rowCount++;
            }
            Console.ResetColor();

            // Print bottom border
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("└" + new string('─', tableWidth - 2) + "┘");
            Console.ResetColor();

            // Print summary
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n Total Records: {rowCount}");
            Console.ResetColor();
        }
    }
}
