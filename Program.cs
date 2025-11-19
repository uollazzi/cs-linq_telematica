// LINQ Language Integrated Query
using cs_linq.DataSource;

var customers = Customers.CustomerList;
var categories = Products.CategoryList;
var products = Products.ProductList;

int[] numbers = [5, 10, 8, 3, 6, 12];

// tornare tutti i numeri pari e poi ordinarli

// SELECT s.num FROM numbers s WHERE ISPARI(s.num) ORDER BU s.num
//alternativa 1: Sintassi di Query (Query Syntax)
var numQuery1 = from num in numbers
                where num % 2 == 0
                orderby num
                select num;

// alternativa 2: Sintassi di Metodo (Method Syntax)
var numQuery2 = numbers
                .Where(num => num % 2 == 0)
                .OrderBy(o => o);

foreach (var n in numQuery2)
{
    Console.WriteLine(n);
}


