using Demo01;
using Demo01.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using static Demo01.ListGenerator;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace LinqDemo
{
    internal class Program
    {
        public static IEnumerable<Order> Customerlist { get; private set; }

        static void Main(string[] args)
        {
            

            #region  1.Return a sequence of just the names of a list of products.

            //var result = from Product in ProductList
            //             select Product.ProductName;
            //result = ProductList.Select(Product => Product.ProductName).ToList();

            //foreach (var item in result) 
            //    Console.WriteLine(item);
            #endregion
            #region Produce a sequence of the uppercase and lowercase versions of each word in the original array(Anonymous Types).
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var result = words.Select(word => new {upper =word.ToUpper(), lower =word.ToLower()});
            //foreach (var item in result) 
            //    Console.WriteLine(item);

            #endregion

            #region Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var result = from a in numbersA
            //             from b in numbersB
            //             where a < b
            //             select new { a, b };
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.a} is less than {item.b}");
            //}
            #endregion

            #region Select all orders where the order total is less than 500.00.
            //var result = from Customer in CustomerList
            //             from orders in Customer.Orders
            //             where orders.Total < 500
            //             select orders;

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion
            #region 5.Determine if the value of int in an array match their position in the array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Select((value, index) => new
            //{
            //    Value = value,
            //    Index = index,
            //    Match = value == index
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Value}:{item.Match}");
            //}
            #endregion
            #region Find all products that are out of stock.
            //var result = ProductList.Where(product => product.UnitsInStock == 0);
            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion
            #region Find all products that are in stock and cost more than 3.00 per unit.
            //var result = ProductList.Where(product => product.UnitsInStock > 0 && product.UnitPrice > 3.00m);
            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion
            #region 3.Returns Numbers whose Position is Match their value int[] Arr = {3,4,2,0,1,5,6};
            //int[] Arr = { 3, 4, 2, 0, 1, 5, 6 };
            //var result =Arr
            //    .Select((value,index) =>  new { value, index } )
            //    .Where(x=>x.value==x.index)
            //    .Select(x=>x.value);
            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion
            #region 4.Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the result
            //var result = ProductList.Select(product => new { product.ProductID, price = product.UnitPrice });
            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion
            #region 5.Select all orders where the order was made in 1998 or later.
            //var result = from Customer in CustomerList
            //             from order in Customer.Orders
            //             where order.OrderDate >=new DateTime(1998,1,1)
            //             select order;
            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region Sort a list of products by name
            //var result = ProductList.OrderBy(product => product.ProductName);
            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion
            #region Sort a list of products by units in stock from highest to lowest.
            //var result = ProductList.OrderByDescending(p => p.UnitPrice);
            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion
            #region Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var result = Arr.OrderBy(x => x.Length).ThenBy(y=>y);
            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion
            #region Sort a list of products, first by category, and then by unit price, from highest to lowest.
            //var result = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            //foreach (var item in result)
            //  Console.WriteLine(item);
            #endregion
            #region Sort first by-word length and then by a case-insensitive descending sort of the words in an  array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr.OrderBy(x => x.Length).ThenByDescending(x => x, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion
            #region Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in  the original array.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var result = Arr.OrderBy(x => x[1]=='i').Reverse();
            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion
        }
    }
}
