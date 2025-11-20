// LINQ Language Integrated Query
using cs_linq.DataSource;

var customers = Customers.CustomerList;
var categories = Products.CategoryList;
var products = Products.ProductList;

int[] numbers = [5, 10, 8, 3, 6, 12];


var soldOutProducts = products
                        .Where(x => x.UnitsInStock == 0 && x.UnitPrice > 21)
                        .OrderByDescending(o => o.UnitPrice);
foreach (var p in soldOutProducts)
{
    Console.WriteLine(p);
}

string[] digits = ["zero", "uno", "due", "tre", "quattro", "cinque", "sei", "sette", "otto", "nove"];
string[] numbersToFind = ["tre", "sei", "dodici"];

var numsFound = digits.Where(x => numbersToFind.Contains(x));

Console.WriteLine("========");
var product = products.Last();
Console.WriteLine(product);

// First, Last, ElementAt, Single
var cominciaConP = products.First(x => x.ProductName.StartsWith("P"));
Console.WriteLine("========");
Console.WriteLine(cominciaConP);

Console.WriteLine("========");

var prodotto = products.SingleOrDefault(x => x.ProductID == 998);
Console.WriteLine(prodotto);

// All, Any, Contains
bool pm3 = digits.Where(x => x.Length > 3).Count() > 0;
pm3 = digits.Any(x => x.Length > 3); // esiste almeno una parola con lunghezza maggiore di 3?

bool l3 = digits.All(x => x.Length == 3); // tutte le parole hanno lunghezza 3?

bool c2 = digits.Contains("due"); // esiste una parola di nome "due"?