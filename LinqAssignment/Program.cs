using static LinqAssignment.ListGenerators;
namespace LinqAssignment
{
   
    internal class Program
    {
        static void Main(string[] args)
        {


            #region LINQ - Restriction Operators

            #region 1.Find all products that are out of stock.

            //var ProductsOutOfStock = ProductList.Where(p => p.UnitsInStock == 0);
            //foreach (var item in ProductsOutOfStock)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion

            #region 2.Find all products that are in stock and cost more than 3.00 per unit.

            //var result = ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 3.Returns digits whose name is shorter than their value.
            //String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var result = Arr.Where((n, i) => n.Length < i);
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item}");
            //}

            #endregion

            #endregion

            #region LINQ - Element Operators

            #region 1.Get first Product out of Stock    
            //var FirstProductOutOfStock = ProductList.FirstOrDefault(p => p.UnitsInStock == 0);

            //Console.WriteLine(FirstProductOutOfStock);
            #endregion

            #region 2.Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            var result = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine(result);


            #endregion

            #region 3.Retrieve the second number greater than 5
            int[] Arr = { 5, 4, 1, 3, 9, 7, 6, 8, 2, 0 };
            var result = Arr.Where(n => n > 5).ElementAt(1);
            Console.WriteLine(result);


            #endregion

            #endregion

            #region LINQ - Aggregate Operators

            //  Q1

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var oddCount = Arr.Count(n => n % 2 != 0);
            //Console.WriteLine(oddCount);

            //Q2 

            //var customerOrders = customers
            //  .Select(c => new { c.CustomerID, OrdersCount = c.Orders.Count() });

            //foreach (var c in customerOrders)
            //    Console.WriteLine($"{c.CustomerID} - {c.OrdersCount}");

            // Q3

            // var categoryProducts = products
            //.GroupBy(p => p.Category)
            //.Select(g => new { Category = g.Key, Count = g.Count() });

            // foreach (var c in categoryProducts)
            //     Console.WriteLine($"{c.Category} - {c.Count}");

            // Q4

            //var total = Arr.Sum();
            //Console.WriteLine(total);

            //Q5

            //string[] dict = File.ReadAllLines("dictionary_english.txt");

            //var totalChars = dict.Sum(w => w.Length);
            //Console.WriteLine($"Total Characters = {totalChars}");



            //Q6 

            //var shortest = dict.Min(w => w.Length);
            //Console.WriteLine($"Shortest Word Length = {shortest}");

            //Q7

            //var longest = dict.Max(w => w.Length);
            //Console.WriteLine($"Longest Word Length = {longest}");

            //Q8

            //var averageLength = dict.Average(w => w.Length);
            //Console.WriteLine($"Average Word Length = {averageLength}");

            #endregion

            #region LINQ - Ordering Operators



            //Q1
            //var sortedByName = products.OrderBy(p => p.ProductName);

            //foreach (var p in sortedByName)
            //    Console.WriteLine(p.ProductName);


            //Q2

            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedWords = Arr.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var w in sortedWords)
            //    Console.WriteLine(w);

            //Q3
            //var sortedByStock = products.OrderByDescending(p => p.UnitsInStock);

            //foreach (var p in sortedByStock)
            //    Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");

            //Q4

            //string[] digits = {"zero", "one", "two", "three", "four",
            //       "five", "six", "seven", "eight", "nine"};

            //var sortedDigits = digits
            //    .OrderBy(d => d.Length)
            //    .ThenBy(d => d);

            //foreach (var d in sortedDigits)
            //    Console.WriteLine(d);

            //Q5

            //string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sorted = words
            //    .OrderBy(w => w.Length)
            //    .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var w in sorted)
            //    Console.WriteLine(w);

            //Q6

            //        var sortedDesc = words
            //.OrderBy(w => w.Length)
            //.ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);

            //        foreach (var w in sortedDesc)
            //            Console.WriteLine(w);




            #endregion

            #region LINQ – Transformation Operators

            //Q1

            //var productNames = products.Select(p => p.ProductName);

            //foreach (var name in productNames)
            //    Console.WriteLine(name);

            //Q2


            //string[] wordsArr = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var resultWords = wordsArr
            //    .Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });

            //foreach (var w in resultWords)
            //    Console.WriteLine($"{w.Upper} - {w.Lower}");



            //Q3

            //        var selectedProducts = products
            //.Select(p => new { p.ProductName, Price = p.UnitPrice, p.Category });

            //        foreach (var p in selectedProducts)
            //            Console.WriteLine($"{p.ProductName} - {p.Price} - {p.Category}");

            //Q4

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var matched = Arr
            //    .Select((n, index) => new { n, index })
            //    .Where(x => x.n == x.index);

            //foreach (var x in matched)
            //    Console.WriteLine($"{x.n} == position {x.index}");


            //Q5

            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var pairs = from a in numbersA
            //            from b in numbersB
            //            where a < b
            //            select new { a, b };

            //foreach (var pair in pairs)
            //    Console.WriteLine($"{pair.a} < {pair.b}");


            #endregion





        }
    }
}