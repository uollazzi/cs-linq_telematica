namespace cs_linq.Models;

public class ProductSlim
{
    public int ID { get; set; }
    public string Name { get; set; }

    public ProductSlim(int id, string name)
    {
        ID = id;
        Name = name;
    }
}