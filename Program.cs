using LINQ.Models;
using static LINQ.DataSources.Source;

namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Seafood products -> Name and Price
            Console.WriteLine("--- Q1: Seafood Products ---");
            var q1 = ProductList
                .Where(p => p.Category == "Seafood")
                .Select(p => new { p.ProductName, p.UnitPrice });

            foreach (var item in q1)
                Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");

            // 2. Only product names
            Console.WriteLine("\n--- Q2: Product Names ---");
            var q2 = ProductList
                .Select(p => p.ProductName)
                .ToList();

            foreach (var name in q2)
                Console.WriteLine(name);

            // 3. Sort by UnitPrice ascending -> Name and Price
            Console.WriteLine("\n--- Q3: Sorted by UnitPrice (Ascending) ---");
            var q3 = ProductList
                .OrderBy(p => p.UnitPrice)
                .Select(p => new { p.ProductName, p.UnitPrice });

            foreach (var item in q3)
                Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");

            // 4. UnitPrice between 10 and 30 (inclusive)
            Console.WriteLine("\n--- Q4: UnitPrice between 10 and 30 ---");
            var q4 = ProductList
                .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

            foreach (var p in q4)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

            // 5. In stock (UnitsInStock > 0) and Category == "Condiments"
            Console.WriteLine("\n--- Q5: In-Stock Condiments ---");
            var q5 = ProductList
                .Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

            foreach (var p in q5)
                Console.WriteLine($"{p.ProductName} (Stock: {p.UnitsInStock})");

            // 6. Anonymous type with Name, Price, and StockStatus
            Console.WriteLine("\n--- Q6: Product Stock Status ---");
            var q6 = ProductList.Select(p => new
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });

            foreach (var item in q6)
                Console.WriteLine($"{item.Name} | {item.Price} | {item.StockStatus}");

            // 7. 1-based position alongside ProductName (e.g., "1. Chai")
            Console.WriteLine("\n--- Q7: Indexed Product Names ---");
            var q7 = ProductList.Select((p, index) => $"{index + 1}. {p.ProductName}");

            foreach (var line in q7)
                Console.WriteLine(line);

            // 8. Sort by Category ascending, then UnitPrice descending
            Console.WriteLine("\n--- Q8: Sort by Category (Asc), then UnitPrice (Desc) ---");
            var q8 = ProductList
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.UnitPrice);

            foreach (var p in q8)
                Console.WriteLine($"{p.Category} | {p.ProductName} | {p.UnitPrice}");

            // 9. "Beverages" sorted by UnitsInStock descending -> Name and Stock
            Console.WriteLine("\n--- Q9: Beverages by Stock (Descending) ---");
            var q9 = ProductList
                .Where(p => p.Category == "Beverages")
                .OrderByDescending(p => p.UnitsInStock)
                .Select(p => new { p.ProductName, p.UnitsInStock });

            foreach (var item in q9)
                Console.WriteLine($"{item.ProductName} - Stock: {item.UnitsInStock}");

            // 10. Query syntax with compound 'from' for orders in 1997 or later
            Console.WriteLine("\n--- Q10: Orders in 1997 or later ---");
            var q10 = from c in CustomerList
                        from o in c.Orders
                        where o.OrderDate.Year >= 1997
                        select new { c.CustomerID, o.OrderDate };

            foreach (var order in q10)
                Console.WriteLine($"{order.CustomerID} - {order.OrderDate:yyyy-MM-dd}");

            // 11. Show position number alongside ProductName (1-based)
            Console.WriteLine("\n--- Q11: Position Number Alongside ProductName ---");
            var q11 = ProductList.Select((p, index) => new
            {
                Position = index + 1,
                p.ProductName
            });

            foreach (var item in q11)
                Console.WriteLine($"{item.Position}: {item.ProductName}");

            // 12. Sort by word length, then case-insensitive alphabetical order
            Console.WriteLine("\n--- Q12: Sort by Length, then Case-Insensitive ---");
            string[] arr12 = { "aPPLE", "AbAcUs", "bRaNcH", "BIUeBeRrY", "ClOvEr", "cHeRry" };
            var q12 = arr12
                .OrderBy(w => w.Length)
                .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            foreach (var word in q12)
                Console.WriteLine(word);

            // 13. Digit words whose second letter is 'i', reversed from original order
            Console.WriteLine("\n--- Q13: Digits with 2nd letter 'i' (Reversed) ---");
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var q13 = digits
                .Where(d => d.Length > 1 && d[1] == 'i')
                .Reverse()
                .ToList();

            foreach (var d in q13)
                Console.WriteLine(d);
        }
    }
}
