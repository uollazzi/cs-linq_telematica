using System.Text.RegularExpressions;
using cs_linq.Models;

namespace cs_linq;

// creo una class statica
// che conterrà solo metodi statici (metodi estensione)
public static class StringExtensions
{
    public static string[] ToWords(this string str)
    {
        return Regex.Split(str, @"[\s\W]+").Where(x => !string.IsNullOrEmpty(x)).ToArray();
    }
}

public static class CustomerExtensions
{
    public static CustomerStats ToCustomerStats(this Customer customer)
    {
        return new CustomerStats()
        {
            Id = customer.CustomerID,
            Name = customer.CompanyName,
            TotaleAcquistato = customer.Orders.Sum(x => x.Total),
            NumeroOrdini = customer.Orders.Count()
        };
    }
}