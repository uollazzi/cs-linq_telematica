using cs_linq;
using cs_linq.DataSource;

int[] ints = [10, 45, 15, 39, 21, 26];
var frase = "Ciao, come va?";

var listaParole = frase.ToWords();
foreach (var p in listaParole)
{
    Console.WriteLine(p);
}

var customers = Customers.CustomerList;

var alfki = customers.Single(x => x.CustomerID == "ALFKI");
var alfkiStats = alfki.ToCustomerStats();
Console.WriteLine(alfkiStats.TotaleAcquistato);

var waStats = customers.Where(x => x.Region == "WA").Select(x => x.ToCustomerStats());
foreach (var c in waStats)
{
    Console.WriteLine($"Id: {c.Id} - Ordini: {c.NumeroOrdini,2} - Totale: {c.TotaleAcquistato.ToString("c")}");
}

