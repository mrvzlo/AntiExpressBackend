using System;

namespace FakeStore.Api;

public class NameGenerator
{
    private static readonly string[] TitleAdjWords = ["Silent", "Crimson", "Shadow", "Eternal", "Broken", "Hidden", "Last", "Golden", "Frozen", "Forgotten", "Distant", "Iron", "Whispering", "Burning", "Fallen", "Secret", "Wild", "Dark"];
    private static readonly string[] TitleNounWords = ["River", "Kingdom", "Garden", "Storm", "Echo", "Path", "Daughter", "Empire", "Sea", "Fire", "Night", "Dawn"];
    private static readonly string[] TechnoBrands = ["Apex", "Nova", "Zenith", "Orbit", "Pulse", "Vertex", "Lumen", "Titan", "Echo", "Nimbus", "Quark", "Helix"];
    private static readonly string[] Lines = ["Pro", "Max", "Ultra", "Mini", "Lite", "Neo", "Prime", "Edge", "Runner"];
    private static readonly string[] LineSuffixes = ["6G", "Turbo", "XXL", "Plus", "5G", "XL"];
    private static readonly string[] BagBrands = ["Voyager", "Nomad", "Trailhead", "Skyline", "Roamer", "Atlas", "Cargo", "Summit", "Drifter", "Harbor", "Pioneer", "Compass"];
    private static readonly string[] BagStyles = ["Carry-On", "Weekender", "Duffel", "Backpack", "Tote", "Briefcase", "Rolling", "Hard-Shell", "Sling", "Messenger"];
    private static readonly string[] Materials = ["Leather", "Canvas", "Nylon", "Mesh", "Waterproof", "Golden", "Silver", "Platinum", "Diamond", "Ruby", "Vintage", "Pearl", "Delicate"];
    private static readonly string[] Jewelry = { "Ring", "Necklace", "Bracelet", "Earrings", "Pendant", "Brooch", "Anklet", "Cuff", "Chain", "Charm" };
    private static readonly string[] Cuisines = { "Italian", "Thai", "Mexican", "Japanese", "Indian", "French", "Greek", "Korean", "Moroccan", "Vietnamese", "Lebanese", "Spanish" };
    private static readonly string[] Dishes = { "Curry", "Risotto", "Tacos", "Ramen", "Paella", "Stir-Fry", "Stew", "Salad", "Soup", "Skewers", "Dumplings", "Noodles", "Bowl", "Wrap", "Flatbread", "Casserole" };
    private static readonly string[] Descriptors = { "Spicy", "Smoky", "Creamy", "Crispy", "Grilled", "Roasted", "Braised", "Zesty", "Herbed", "Charred", "Glazed", "Tangy" };
    private static readonly string[] Ingredients = { "Chicken", "Beef", "Lamb", "Tofu", "Shrimp", "Mushroom", "Chickpea", "Eggplant", "Salmon", "Pork", "Lentil", "Paneer" };
    private static readonly string[] Toys = { "Bear", "Robot", "Dinosaur", "Puzzle", "Blocks", "Train", "Doll", "Rocket", "Castle", "Puppy", "Kitchen", "Race Car", "Dragon", "Farm", "Toolset", "Drum" };
    private static readonly string[] Furniture = { "Sofa", "Armchair", "Dining Table", "Coffee Table", "Bookshelf", "Wardrobe", "Bed Frame", "Nightstand", "Desk", "Sideboard", "Bench", "Cabinet", "Ottoman", "Dresser", "Console Table" };
    private static readonly string[] Styles = { "Modern", "Scandinavian", "Rustic", "Industrial", "Mid-Century", "Minimalist", "Traditional", "Farmhouse", "Contemporary", "Vintage" };
    private static readonly string[] Cars = { "Sedan", "Coupe", "Hatchback", "SUV", "Crossover", "Wagon", "Convertible", "Pickup", "Roadster", "Minivan" };
    private static readonly string[] CarTrims = { "Base", "Sport", "Touring", "Premium", "Limited", "GT", "S", "SE", "LX", "EX", "Ultra", "Rally" };
    private static readonly string[] CarModel = { "Falcon", "Comet", "Tempest", "Ranger", "Voyager", "Summit", "Drifter", "Striker", "Mariner", "Nomad", "Bolt", "Crest" };
    private static readonly string[] ShoeModels = { "Glide", "Pulse", "Dash", "Trail", "Cloud", "Spark", "Bolt", "Echo", "Flow", "Surge", "Crest" };
    private static readonly string[] ShoeStyles = { "Sneaker", "Shoe", "Trainer", "Loafer", "Boot", "Sandals", "Slipper", "Cleats", "Hiking Boot", "Slip-On", "Oxford", "Court Shoe" };

    public static void SetName(Product product)
    {
        var rand = new Random(Product.IdToInt(product.Id));
        switch (product.Category)
        {
            case ProductCategory.Phones:
                product.Title = GeneratePhoneName(rand);
                return;
            case ProductCategory.Books:
                product.Title = GenerateBookName(rand);
                return;
            case ProductCategory.Bags:
                product.Title = GenerateBagName(rand);
                return;
            case ProductCategory.Jewelry:
                product.Title = GenerateJewelryName(rand);
                return;
            case ProductCategory.Grocery:
                product.Title = GenerateFoodName(rand);
                return;
            case ProductCategory.Toys:
                product.Title = GenerateToyName(rand);
                return;
            case ProductCategory.Furniture:
                product.Title = GenerateFurnitureName(rand);
                return;
            case ProductCategory.Auto:
                product.Title = GenerateCarName(rand);
                return;
            case ProductCategory.Shoes:
                product.Title = GenerateShoeName(rand);
                return;
        }
    }

    public static string GenerateBookName(Random rand)
    {
        var baseTitle = GetRandom(rand, TitleAdjWords) + " " + GetRandom(rand, TitleNounWords);
        if (rand.Next(2) == 0)
            baseTitle = GetRandom(rand, TitleAdjWords) + " " + baseTitle;
        if (rand.Next(2) == 0)
            baseTitle += " vol " + (rand.Next(10) + 1);
        return baseTitle;
    }

    public static string GeneratePhoneName(Random rand)
    {
        var baseTitle = GetRandom(rand, TechnoBrands) + " " + GetRandom(rand, Lines);
        if (rand.Next(2) == 0)
            baseTitle += " " + (rand.Next(20) + 5);
        if (rand.Next(2) == 0)
            baseTitle += " " + GetRandom(rand, Lines);
        if (rand.Next(2) == 0)
            baseTitle += " " + GetRandom(rand, LineSuffixes);
        baseTitle += " " + (rand.Next(99) + 1) * 10 + "GB";
        return baseTitle;
    }

    public static string GenerateShoeName(Random rand)
    {
        var baseTitle = GetRandom(rand, ShoeModels) + " " + GetRandom(rand, ShoeStyles);
        if (rand.Next(2) == 0)
            baseTitle += " " + GetRandom(rand, LineSuffixes);
        return baseTitle;
    }

    public static string GenerateBagName(Random rand)
    {
        var baseTitle = $"{GetRandom(rand, Materials)} {GetRandom(rand, BagBrands)} {GetRandom(rand, BagStyles)}";
        return baseTitle;
    }

    public static string GenerateJewelryName(Random rand)
    {
        var baseTitle = $"{GetRandom(rand, Materials)}-{GetRandom(rand, Materials)} {GetRandom(rand, Jewelry)}";
        return baseTitle;
    }

    public static string GenerateFurnitureName(Random rand)
    {
        var baseTitle = GetRandom(rand, Furniture);
        if (rand.Next(3) > 0)
            baseTitle = GetRandom(rand, Materials) + " " + baseTitle;
        if (rand.Next(5) > 0)
            baseTitle = GetRandom(rand, Styles) + " " + baseTitle;
        return baseTitle;
    }

    public static string GenerateCarName(Random rand)
    {
        var baseTitle = rand.Next(200) + 1900 + "";
        if (rand.Next(3) > 0)
            baseTitle += " " + GetRandom(rand, CarTrims);
        if (rand.Next(5) > 0)
            baseTitle += " " + GetRandom(rand, CarModel);
        baseTitle += " " + GetRandom(rand, Cars);
        return baseTitle;
    }

    public static string GenerateToyName(Random rand)
    {
        var baseTitle = $"{GetRandom(rand, Materials)} {GetRandom(rand, Toys)}";
        return baseTitle;
    }

    public static string GenerateFoodName(Random rand)
    {
        var baseTitle = $"{GetRandom(rand, Descriptors)} {GetRandom(rand, Dishes)} with {GetRandom(rand, Ingredients)}";
        if (rand.Next(3) == 0)
            baseTitle = $"{GetRandom(rand, Cuisines)} " + baseTitle;
        return baseTitle;
    }

    private static string GetRandom(Random rand, string[] list) => list[rand.Next(list.Length)];
}
