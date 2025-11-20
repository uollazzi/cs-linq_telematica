// LINQ Language Integrated Query
using cs_linq.DataSource;
using cs_linq.Models;

var customers = Customers.CustomerList;
var categories = Products.CategoryList;
var products = Products.ProductList;

int[] numbers = [5, 10, 8, 3, 6, 12];

// select
var numbersPlusOne = numbers.Select(x => x + 1);
Console.WriteLine(string.Join(",", numbersPlusOne));

Console.WriteLine("=========");
var productNames = products.Select(x => x.ProductName);

// tipi anonimi
var gigi = new { Nome = "Gigi", Cognome = "Rossi" };
Console.WriteLine(gigi.Cognome);

var productsSlim = products.Select(x => new { ID = x.ProductID, Name = x.ProductName });
foreach (var p in productsSlim)
{
    Console.WriteLine($"{p.ID} - {p.Name}");
}

var typedProductsSlim = products.Select(x => new ProductSlim(x.ProductID, x.ProductName));