using Linq_2.DataSources;

namespace Linq_2;

internal class Program
{
    static void Main(string[] args)
    {
        // 1. Get top 3 most expensive products
        var top3ExpensiveProducts = Source.ProductList
            .OrderByDescending(p => p.UnitPrice)
            .Take(3);
        Console.WriteLine("Top 3 most expensive products:");
        top3ExpensiveProducts.ToList().ForEach(Console.WriteLine);

        // 2. show page 2 of products, with page size = 5 
        var pageSize = 5;
        var pageNumber = 2;
        var pagedProducts = Source.ProductList
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);
        Console.WriteLine($"\nProducts on page {pageNumber} (page size = {pageSize}):");
        pagedProducts.ToList().ForEach(Console.WriteLine);
        // 3. Take products from the list as long as Their UnitPrice is less than $25 (list is ordered by price).
        var productsUnder25 = Source.ProductList
            .OrderBy(p => p.UnitPrice)
            .TakeWhile(p => p.UnitPrice < 25);
        Console.WriteLine("\nProducts with UnitPrice less than $25:");
        productsUnder25.ToList().ForEach(Console.WriteLine);
        // 4. Check if ALL products in the "Seafood" category are in stock
        var allSafoodInStock = Source.ProductList
            .Where(p => string.Equals(p.Category, "Seafood", StringComparison.OrdinalIgnoreCase))
            .All(p => p.UnitsInStock > 0);
        Console.WriteLine($"\nAll products in the 'Seafood' category are in stock: {allSafoodInStock}");
        // 5. Check if the ID list contains 9
        int[] ids = { 3, 9, 13, 18 };
        var contains9 = ids.Contains(9);
        Console.WriteLine($"\nID list contains 9: {contains9}");
        // 6. Group all products by Category and print each group with its product count.  
        var productsByCategory = Source.ProductList
            .GroupBy(p => p.Category)
            .Select(g => new { CategoryName = g.Key, ProductCount = g.Count() });
        Console.WriteLine("\nProducts grouped by category with product count:");
        productsByCategory.ToList().ForEach(Console.WriteLine);
        // 7. Group products by Category and project only product names per group 
        var productNamesByCategory = Source.ProductList
            .GroupBy(p => p.Category)
            .Select(g => new { CategoryName = g.Key, ProductNames = g.Select(p => p.ProductName) });
        Console.WriteLine("\nProducts grouped by category with product names:");
        productNamesByCategory.ToList().ForEach(g =>
        {
            Console.WriteLine($"Category: {g.CategoryName}");
            foreach (var name in g.ProductNames)
            {
                Console.WriteLine($" - {name}");
            }
        });
        //8. Find all categories that have MORE THAN 3 products 
        var categoriesWithMoreThan3Products = Source.ProductList
            .GroupBy(p => p.Category)
            .Where(g => g.Count() > 3)
            .Select(g => g.Key);
        Console.WriteLine("\nCategories with more than 3 products:");
        categoriesWithMoreThan3Products.ToList().ForEach(Console.WriteLine);
        // 9. Using QUERY SYNTAX, group customers by Country, and for each
        // group select { Country, Count, TotalOrderValue }
        var customerGroupsByCountry = from c in Source.CustomerList
                                      group c by c.Country into countryGroup
                                      select new
                                      {
                                          Country = countryGroup.Key,
                                          Count = countryGroup.Count(),
                                          TotalOrderValue = countryGroup.Sum(c => c.Orders.Sum(o => o.Total))
                                      };
        Console.WriteLine("\nCustomers grouped by country with count and total order value:");
        customerGroupsByCountry.ToList().ForEach(g =>
        {
            Console.WriteLine($"Country: {g.Country}, Count: {g.Count}, Total Order Value: {g.TotalOrderValue:C}");
        });
        // 10. Calculate the total number of units in stock across all products
        var totalUnitsInStock = Source.ProductList.Sum(p => p.UnitsInStock);
        Console.WriteLine($"\nTotal number of units in stock across all products: {totalUnitsInStock}");
        //11. Find the CHEAPEST and MOST EXPENSIVE product prices
        var cheapestPrice = Source.ProductList.Min(p => p.UnitPrice);
        var mostExpensivePrice = Source.ProductList.Max(p => p.UnitPrice);
        Console.WriteLine($"\nCheapest product price: {cheapestPrice:C}");
        Console.WriteLine($"Most expensive product price: {mostExpensivePrice:C}");
        // 12. Get a distinct list of all product categories
        var distinctCategories = Source.ProductList
            .Select(p => p.Category)
            .Distinct(StringComparer.OrdinalIgnoreCase);
        Console.WriteLine("\nDistinct list of all product categories:");
        distinctCategories.ToList().ForEach(Console.WriteLine);
        // 13. find product IDs that are in setA but NOT in setB
        int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
        int[] setB = { 3, 6, 9, 12, 15, 13 };
        var exceptionIds = setA.Except(setB);
        Console.WriteLine("\nProduct IDs that are in setA but NOT in setB:");
        exceptionIds.ToList().ForEach(Console.WriteLine);
        //14. Find countries that appear in list1 but NOT in list2
        // (case-insensitive).

        string[] list1 = { "Germany", "France", "UK", "Spain" };
        string[] list2 = { "france", "SPAIN", "Italy" };
        var exceptionIds2 = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
        Console.WriteLine("\nCountries that appear in list1 but NOT in list2 (case-insensitive):");
        exceptionIds2.ToList().ForEach(Console.WriteLine);
        // 15. Build a Dictionary<int, Product> keyed by ProductID. Then retrieve and print the product with ID = 18.
        var productDictionary = Source.ProductList.ToDictionary(p => p.ProductID);
        Console.WriteLine("\nRetrieving product with ID = 18 from the dictionary:");
        if (productDictionary.TryGetValue(18, out var product))
        {
            Console.WriteLine(product);
        }
        else
        {
            Console.WriteLine("Product with ID = 18 not found in the dictionary.");
        }
        //16. Get the first product whose price is greater than $50  
        var firstProductGreaterThan50 = Source.ProductList.FirstOrDefault((p) => p.UnitPrice > 50m);
        Console.WriteLine($"\nThe first product whose price is greater than $50: {(firstProductGreaterThan50 == null ? "No product found" : $"\n{firstProductGreaterThan50}")}");
        //17. Try to get the first product with a price > $500. it returns null instead of throwing.
        var firstProductGreaterThan500 = Source.ProductList.FirstOrDefault((p) => p.UnitPrice > 500m);
        Console.WriteLine($"\nThe first product whose price is greater than $500: {(firstProductGreaterThan500 == null ? "No product found" : $"\n{firstProductGreaterThan500}")}");
        // 18. Generate a multiplication table row for 7
        var multiplicationTableRowFor7 = Enumerable.Range(1, 12)
            .Select(i => $"7 x {i} = {7 * i}");
        Console.WriteLine("\nMultiplication table row for 7:");
        multiplicationTableRowFor7.ToList().ForEach(Console.WriteLine);
        // 19. Generate even numbers between 1 and 30.
        var evenNumbersBetween1And30 = Enumerable.Range(1, 30)
            .Where(i => i % 2 == 0);
        Console.WriteLine("\nEven numbers between 1 and 30:");
        evenNumbersBetween1And30.ToList().ForEach(Console.WriteLine);
        // 20. Concatenate the first 3 product names with the first 3  customer company names into a single sequence.
        var concatenatedNames = Source.ProductList
            .Take(3)
            .Select(p => p.ProductName)
            .Concat(Source.CustomerList
                .Take(3)
                .Select(c => c.CompanyName));
        Console.WriteLine("\nConcatenated product names and customer company names:");
        concatenatedNames.ToList().ForEach(Console.WriteLine);
        // 21. Pair each product with a customer (by position) and produce a string "ProductName sold to CompanyName".
        var pairedProductsAndCustomers = Source.ProductList
            .Zip(Source.CustomerList, (p, c) => $"Product {p.ProductName} sold to {c.CompanyName}");
        Console.WriteLine("\nPaired products and customers:");
        pairedProductsAndCustomers.ToList().ForEach(Console.WriteLine);

    }
}
