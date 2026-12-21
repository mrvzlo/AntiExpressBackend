using System;
using AutoBogus;
using Bogus;

namespace FakeStore.Api;

public class Review
{
    public int Rating { get; set; }
    public string Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public string User { get; set; }

    public static List<Review> GenerateList(string id, int count = 20) => ConfigureFaker(Product.IdToInt(id)).Generate(count);

    private static Faker<Review> ConfigureFaker(int seed) =>
        new AutoFaker<Review>()
            .UseSeed(seed)
            .RuleFor(x => x.Rating, f => f.Random.Double(2, 5))
            .RuleFor(x => x.CreatedAt, f => f.Date.Past())
            .RuleFor(x => x.Description, f => f.Rant.Review())
            .RuleFor(x => x.User, f => f.Name.FullName());
}
