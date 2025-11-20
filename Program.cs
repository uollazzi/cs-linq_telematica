using cs_linq.DataSource;

var products = Products.ProductList;

var sortedProducts = products.OrderBy(o => o.ProductName);

var sortedProductsByStock = products.OrderByDescending(o => o.UnitsInStock);

var sortedProductsByCategoryAndPrice =
    products.OrderBy(o => o.Category)
            .ThenByDescending(o => o.UnitPrice);

foreach (var p in sortedProductsByCategoryAndPrice)
{
    Console.WriteLine(p);
}

Console.WriteLine("=========");
// TAKE, SKIP
foreach (var p in sortedProductsByCategoryAndPrice.Take(3))
{
    Console.WriteLine(p);
}

int pageSize = 15;
int pageNumber = 1;
foreach (var p in sortedProductsByCategoryAndPrice.Skip((pageNumber - 1) * pageSize).Take(pageSize))
{
    Console.WriteLine(p);
}
