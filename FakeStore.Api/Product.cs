using System;
using AutoBogus;
using Bogus;

namespace FakeStore.Api;

public class Product
{
    public string? Id { get; set; }
    public string? SellerId { get; set; }
    public string? Title { get; set; }
    public double Rating { get; set; }
    public double Price { get; set; }
    public int Sold { get; set; }
    public string? Description { get; set; }
    public string? Origin { get; set; }
    public double Sale { get; set; }
    public double Vat { get; set; }
    public DateTime SaleEnds { get; set; }
    public ProductCategory Category { get; set; }
    public string[]? Tags { get; set; }

    public static Product Generate(string? id = null)
    {
        var entity = ConfigureFaker(IdToInt(id)).Generate();
        if (id != null)
            entity.Id = id;
        NameGenerator.SetName(entity);
        return entity;
    }

    public static List<Product> GenerateList(int page = 0, int count = 20)
    {
        var list = new List<Product>();
        for (var i = 0; i < count; i++)
        {
            var faker = $"{DateTime.Now.Millisecond}{page:D3}{i:D3}";
            list.Add(Generate(faker));
        }
        return list;
    }

    private static Faker<Product> ConfigureFaker(int seed) =>
        new AutoFaker<Product>()
            .UseSeed(seed)
            .RuleFor(x => x.Id, f => f.Commerce.Ean13())
            .RuleFor(x => x.Title, f => f.Commerce.ProductName())
            .RuleFor(x => x.Description, f => f.Commerce.ProductDescription())
            .RuleFor(x => x.Price, f => f.Random.Double(3, 1000))
            .RuleFor(x => x.Rating, f => f.Random.Double(3, 5))
            .RuleFor(x => x.Sold, f => f.Random.Int(100, 100000))
            .RuleFor(x => x.Sale, f => f.Random.Double(0, 1))
            .RuleFor(x => x.Vat, f => f.Random.Double(0, 10))
            .RuleFor(x => x.Tags, f => f.Commerce.Categories(5))
            .RuleFor(x => x.SellerId, f => f.Company.CompanyName())
            .RuleFor(x => x.SaleEnds, f => f.Date.Soon())
            .RuleFor(x => x.Origin, f => f.Address.Country());

    public static int IdToInt(string? id) => unchecked((int)long.Parse(id!));
}
