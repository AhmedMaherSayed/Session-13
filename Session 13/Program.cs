using System.Net.WebSockets;
using System.Text.RegularExpressions;
using static Session_13.ListGenerators;
namespace Session_13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Category 6: Aggregate Operators (Immediate Exceution)
            // Count(), Max(), MaxBy(), Min(), MinBy(), Sum(), Average(), Aggregate()
            //var result = ProductList.Count(p => p.UnitsInStock == 0);

            //var result = ProductList.MaxBy(p => p.UnitPrice);

            //var result = ProductList.MinBy(p => p.ProductName);
            //var result = ProductList.MinBy(p => p.UnitPrice);

            //int[] nums = { 1, 0, -1, 2, 3, 2, 10, 5, 4, 3 };

            //var result = nums.Sum();
            //var result = nums.Sum(n => n % 2 == 0);

            //var result = ProductList.Average(p => p.UnitPrice);

            //var result = nums.Average();

            //string[] names = { "Ahmed", "Mohammed", "Maher" };

            //var agg = names.Aggregate((str1, str2) => $"{str1} {str2}");
            //Console.WriteLine(agg);
            #endregion

            #region Category 7: Generation Operators
            //var nums = Enumerable.Range(1, 100).ToArray();

            //var nums = Enumerable.Repeat(2, 10);

            //var nums = Enumerable.Empty<int>();
            //foreach (var num in nums)
            //{
            //    Console.WriteLine(num);
            //}
            #endregion

            #region Category 8: Set Operators - Union Family
            // Union(), Concat(), Distinct(), Intersect(), Except()

            //var seq1 = Enumerable.Range(0, 100);
            //var seq2 = Enumerable.Range(50, 100);

            //var result = seq1.Union(seq2);

            //var result = seq1.Intersect(seq2);

            //var result = seq1.Concat(seq2);

            //var result = seq1.Except(seq2);

            //var disNumbers = result.Distinct(); 


            //var seq1 = new List<Product>() { new Product() {ProductID = 1, ProductName = "Chai", Category = "Beverages",
            //                UnitPrice = 18.00M, UnitsInStock = 100},
            //            new Product{ ProductID = 2, ProductName = "Chang", Category = "Beverages",
            //            UnitPrice = 19.0000M, UnitsInStock = 17 },
            //          new Product{ ProductID = 3, ProductName = "Aniseed Syrup", Category = "Condiments",
            //            UnitPrice = 10.0000M, UnitsInStock = 13 } };
            //var seq2 = new List<Product>() { new Product() {ProductID = 1, ProductName = "Chai", Category = "Beverages",
            //                UnitPrice = 18.00M, UnitsInStock = 100},
            //    new Product{ ProductID = 4, ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments",
            //            UnitPrice = 22.0000M, UnitsInStock = 53 },
            //          new Product{ ProductID = 5, ProductName = "Chef Anton's Gumbo Mix", Category = "Condiments",
            //            UnitPrice = 21.3500M, UnitsInStock = 0 } };

            //var result = seq1.IntersectBy(
            //    seq2.Select(
            //        p => new { Id = p.ProductID, Name = p.ProductName }), 
            //        pro => new { Id = pro.ProductID, Name = pro.ProductName });


            //foreach (var e in result)
            //{
            //    Console.WriteLine(e);
            //}
            #endregion

            #region Category 9: Qunatifer operators - Return boolean
            // Any(), All(), SequenceEqual()

            //Console.WriteLine(ProductList.Any(p => p.UnitsInStock == 1444440));
            //Console.WriteLine(ProductList.All(p => p.UnitsInStock == 0));
            //Console.WriteLine(ProductList.All(p => p.UnitPrice > 0));


            //var seq1 = Enumerable.Range(0, 100);
            //var seq2 = Enumerable.Range(0, 101);

            //Console.WriteLine(seq1.SequenceEqual(seq2));
            #endregion

            #region Category 10: Zipping Operator
            //var words = new List<string>() { "Ten", "Twenty", "Thirty", "Fourty" };
            //int[] numbers = { 10, 20, 30, 40, 50, 60 };

            //var result = words.Zip(numbers, (word, number) => $"{number} - {word}");

            //var result = numbers.Zip(words);
            //foreach (var e in result)
            //{
            //    Console.WriteLine(e);
            //}
            #endregion

            #region File
            //var totalNumberofCharactersInFile = File.ReadAllText("dictionary_english.txt");
            #endregion

            #region Category 11: Grouping Operators 
            //var categories = ProductList.GroupBy(p => p.Category);// Fluent Syntax

            //var categories = from p in ProductList
            //                 group p by p.Category; // Query Syntax



            //var categories = from p in ProductList
            //                 where p.UnitsInStock > 0
            //                 group p by p.Category
            //                 into Category
            //                 where Category.Count() > 10
            //                 select Category;


            //foreach (var category in categories)
            //{
            //    Console.WriteLine(category.Key);

            //    foreach (var product in category)
            //    {
            //        Console.WriteLine(product);
            //    }
            //}
            #endregion

            #region Category 12: Partitioning Operators
            // Task, Skip, TaskLast, SkipLast, TaskWhile, SkipWhile

            // Get the first 3 Products that are Out Of Stock
            //var result = ProductList.Where(p => p.UnitsInStock == 0)
            //                        .Take(3);
            //var result = ProductList.Where(p => p.UnitsInStock == 0)
            //                        .TakeLast(3);

            // //// Get all but the first 2 Products that are Out Of Stock 
            //var result = ProductList.Where(p => p.UnitsInStock == 0)
            //                        .Skip(1);

            //var result = ProductList.Where(p => p.UnitsInStock == 0)
            //                        .SkipLast(1);

            //int[] Numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Numbers.SkipWhile(n => n % 3 != 0);
            //var result = Numbers.TakeWhile(n => n % 3 != 0);

            //var result = Numbers.TakeWhile((n, i) => n > i);

            //foreach (var e in result)
            //{
            //    Console.WriteLine(e);
            //}
            #endregion

            #region Category 13: Join Operators
            // Join(), GroupJoin()


            #endregion

            #region Let & Into
            //// from these Sequence remove vowels from each element
            ////aeiouAEIOU

            List<string> Names = new List<string> {"Abdo","Ahmed","Saleh","Youssef","Ibrahim"};

            //var result = from name in Names
            //             select Regex.Replace(name, "[aeiouAEIOU]", "");

            // into
            //var result = from name in Names
            //             select Regex.Replace(name, "[aeiouAEIOU]", "")
            //             into NoOFCharName
            //             where NoOFCharName.Count() >= 3
            //             select NoOFCharName;
            // Let
            var result = from name in Names
                        let NoOFCharName = Regex.Replace(name, "[aeiouAEIOU]", "")
                         where NoOFCharName.Count() >= 3
                         select NoOFCharName;

            foreach (var name in result)
                Console.WriteLine(name);
            #endregion
        }
    }
}
