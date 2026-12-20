using System;

namespace FakeStore.Api;

public class NameGenerator
{
    private static readonly Random rand = new();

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
        switch (product.Category)
        {
            case ProductCategory.Phones:
                product.Title = GeneratePhoneName();
                return;
            case ProductCategory.Books:
                product.Title = GenerateBookName();
                return;
            case ProductCategory.Bags:
                product.Title = GenerateBagName();
                return;
            case ProductCategory.Jewelry:
                product.Title = GenerateJewelryName();
                return;
            case ProductCategory.Grocery:
                product.Title = GenerateFoodName();
                return;
            case ProductCategory.Toys:
                product.Title = GenerateToyName();
                return;
            case ProductCategory.Furniture:
                product.Title = GenerateFurnitureName();
                return;
            case ProductCategory.Auto:
                product.Title = GenerateCarName();
                return;
            case ProductCategory.Shoes:
                product.Title = GenerateShoeName();
                return;
        }
    }

    public static string GenerateBookName()
    {
        var baseTitle = GetRandom(TitleAdjWords) + " " + GetRandom(TitleNounWords);
        if (rand.Next(2) == 0)
            baseTitle = GetRandom(TitleAdjWords) + " " + baseTitle;
        if (rand.Next(2) == 0)
            baseTitle += " vol " + (rand.Next(10) + 1);
        return baseTitle;
    }

    public static string GeneratePhoneName()
    {
        var baseTitle = GetRandom(TechnoBrands) + " " + GetRandom(Lines);
        if (rand.Next(2) == 0)
            baseTitle += " " + (rand.Next(20) + 5);
        if (rand.Next(2) == 0)
            baseTitle += " " + GetRandom(Lines);
        if (rand.Next(2) == 0)
            baseTitle += " " + GetRandom(LineSuffixes);
        baseTitle += " " + (rand.Next(99) + 1) * 10 + "GB";
        return baseTitle;
    }

    public static string GenerateShoeName()
    {
        var baseTitle = GetRandom(ShoeModels) + " " + GetRandom(ShoeStyles);
        if (rand.Next(2) == 0)
            baseTitle += " " + GetRandom(LineSuffixes);
        return baseTitle;
    }

    public static string GenerateBagName()
    {
        var baseTitle = $"{GetRandom(Materials)} {GetRandom(BagBrands)} {GetRandom(BagStyles)}";
        return baseTitle;
    }

    public static string GenerateJewelryName()
    {
        var baseTitle = $"{GetRandom(Materials)}-{GetRandom(Materials)} {GetRandom(Jewelry)}";
        return baseTitle;
    }

    public static string GenerateFurnitureName()
    {
        var baseTitle = GetRandom(Furniture);
        if (rand.Next(3) > 0)
            baseTitle = GetRandom(Materials) + " " + baseTitle;
        if (rand.Next(5) > 0)
            baseTitle = GetRandom(Styles) + " " + baseTitle;
        return baseTitle;
    }

    public static string GenerateCarName()
    {
        var baseTitle = rand.Next(200) + 1900 + "";
        if (rand.Next(3) > 0)
            baseTitle += " " + GetRandom(CarTrims);
        if (rand.Next(5) > 0)
            baseTitle += " " + GetRandom(CarModel);
        baseTitle += " " + GetRandom(Cars);
        return baseTitle;
    }

    public static string GenerateToyName()
    {
        var baseTitle = $"{GetRandom(Materials)} {GetRandom(Toys)}";
        return baseTitle;
    }

    public static string GenerateFoodName()
    {
        var baseTitle = $"{GetRandom(Descriptors)} {GetRandom(Dishes)} with {GetRandom(Ingredients)}";
        if (rand.Next(3) == 0)
            baseTitle = $"{GetRandom(Cuisines)} " + baseTitle;
        return baseTitle;
    }

    private static string GetRandom(string[] list) => list[rand.Next(list.Length)];
}
