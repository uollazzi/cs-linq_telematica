// LINQ Language Integrated Query
using cs_linq.DataSource;
using cs_linq.Models;

/*
1. Creare una classe OrdineEuro con costruttore e con le proprietà
   - decimal TotaleEuro
   - DateTime Data
2. Creare una classe Cliente con costruttore e con le proprietà
   - string Id
   - string Nome
   - string Indirizzo
   - IEnumerable<OrdineEuro> Ordini
3. cercare tutti i customers USA con nome che cominci con la lettera L
4. proiettare (Select) il risultato sulle nuove classi create (Cliente, OrdineEuro) specificando
   - Cliente.Indirizzo = Address + PostalCode + City
   - Oridne.TotaleEuro = Total * 0.9 (tasso di cambio Dollaro => Euro)
5. per ogni cliente loggare:
   - una riga con Nome e Indirizzo del cliente
   - una riga per ogni ordine del cliente con: TAB + Data + TotaleEuro (con simbolo della valuta)
*/
var customers = Customers.CustomerList;

var clienti = customers
    .Where(x => x.Country == "USA" && x.CompanyName.StartsWith("L"))
    .Select(c => new Cliente(c.CustomerID,
                             c.CompanyName,
                             ComponiIndirizzo(c.Address, c.PostalCode, c.City),
                             c.Orders.Select(o => new OrdineEuro(o.OrderDate, o.Total * 0.9M))
                             ));

string ComponiIndirizzo(string address, string postalCode, string city)
{
    return $"{address.Trim()}, {postalCode.ToUpper()} {city}";
}

foreach (var c in clienti)
{
    Console.WriteLine($"{c.Nome} - {c.Indirizzo}");
    foreach (var o in c.Ordini)
    {
        Console.WriteLine($"\t{o.Data:dd/MM/yyyy} - {o.TotaleEuro.ToString("c")}");
    }
}