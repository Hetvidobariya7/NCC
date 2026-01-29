using Microsoft.AspNetCore.Mvc;
using NCC.Models; // We'll define a simple internal model here or use dynamic

namespace NCC.Controllers
{
    public class ProductController : Controller
    {
        // Define the Product Class here internally for simplicity
        public class Product
        {
            public int Id { get; set; }
            public required string Name { get; set; }
            public required string Description { get; set; }
            public required string ImageUrl { get; set; }
            public required List<string> Benefits { get; set; }
            public required string HowToUse { get; set; }
            public required string Ingredients { get; set; }
        }

        // Your Hardcoded Data List
        private static List<Product> ProductList = new List<Product>
        {
                new Product { 
        Id = 1, 
        Name = "Namo Power Kit", 
        Description = "This Power Kit is your crop's all-in-one energy booster! It's specially formulated to support plants during critical growth phases, ensuring strong root development and maximum yield. It’s like giving your crop a complete health package!", 
        ImageUrl = "/images/powerkit.png", // Image for POWER KIT
        Benefits = new List<string> { 
            "Gives energy for strong, fast growth", 
            "Maximizes flowering and fruiting", 
            "Increases crop resistance to stress", 
            "Guaranteed boost for a bigger harvest" 
        },
        HowToUse = "Use as directed on the package insert. Best results when applied at the vegetative and flowering stages.",
        Ingredients = "A powerful blend of macro and micronutrients."
    },
    new Product { 
        Id = 2, 
        Name = "Namo Bio N.P.K. (Carrier Based Consortia)", 
        Description = "A Bio Fertilizer! This N.P.K. mix contains special beneficial bacteria (NFB, PSB, KMB) that work naturally to make Nitrogen, Phosphorus, and Potassium easily available to your plants. This is the natural way to nourish your soil and crop!", 
        ImageUrl = "/images/npk.png", // Image for BIO N.P.K.
        Benefits = new List<string> { 
            "Naturally feeds your crop N, P, and K", 
            "Improves soil health and structure", 
            "Reduces the need for chemical fertilizers", 
            "Contains 1x10^8 CFU per gram for high efficiency" 
        },
        HowToUse = "Mix with seeds before sowing, or apply directly to the soil near the roots.",
        Ingredients = "Carrier Based Consortia with NFB, PSB, and KMB (1x10^8 CFU/gm each)."
    },
    new Product { 
        Id = 3, 
        Name = "Soil Power (Ca-Mg-S Granular)", 
        Description = "This Soil Power fertilizer provides Calcium (Ca), Magnesium (Mg), and Sulfur (S) in a granular form. These are the secondary nutrients that are **most missed**! It ensures strong cell walls, deep green leaves (chlorophyll), and essential protein formation.", 
        ImageUrl = "/images/soilpower.png", // Image for SOIL POWER
        Benefits = new List<string> { 
            "Makes plant stems and roots strong", 
            "Fixes yellowing of leaves (chlorosis)", 
            "Crucial for high-quality fruits and seeds", 
            "Easy-to-apply granular form for soil use" 
        },
        HowToUse = "Broadcast evenly onto the field and mix with the soil or apply with basal fertilizers.",
        Ingredients = "Ca, Mg, and S in granular fertilizer form."
    },
    new Product { 
        Id = 4, 
        Name = "Namo PROM (Phosphate Rich Organic Manure)", 
        Description = "A PROM is the best mix of organic matter and rich phosphorus. It helps roots grow long and strong, boosts flowering, and is great for your long-term soil health. It's safe, organic, and gives excellent results!", 
        ImageUrl = "/images/prom.png", // Image for PROM
        Benefits = new List<string> { 
            "Phosphate available to crops for longer time", 
            "Improves soil's water holding capacity", 
            "Boosts root growth and strong establishment", 
            "Fully organic and eco-friendly" 
        },
        HowToUse = "Apply directly to the soil before or during sowing, or as top dressing.",
        Ingredients = "Phosphate Rich Organic Manure."
    },
    new Product { 
        Id = 8, 
        Name = "Namo Zinc 5+ (Micro Nutrient Fertilizer)", 
        Description = "A powerful, Soil Application Micronutrient Fertilizer. Zinc is essential for plant hormone production and growth. This formula ensures your crop gets the vital Zinc it needs for robust growth and excellent quality produce.", 
        ImageUrl = "/images/zinc 5.png", // Image for ZINC 5+
        Benefits = new List<string> { 
            "Quickly corrects Zinc deficiency in soil", 
            "Boosts growth hormones for bigger plants", 
            "Improves starch and seed quality", 
            "Easy application for all crops" 
        },
        HowToUse = "Apply directly to the soil. Please check the label for crop-specific dosage.",
        Ingredients = "Zinc-based Soil Application Micro Nutrient Fertilizer."
    },
    new Product { 
        Id = 9, 
        Name = "Namo Bio KMB (Bio Potash)", 
        Description = "A specialized Bio Potash fertilizer containing Potassium Mobilizing Biofertilizer (KMB). It wakes up the locked-up Potassium in your soil, making it available for your plants. Potassium is key for healthy immunity and strong fruit development.", 
        ImageUrl = "/images/biokmg.png", // Image for BIO KMB
        Benefits = new List<string> { 
            "Unlocks Potassium already in the soil", 
            "Boosts crop immunity against diseases", 
            "Improves fruit size, color, and sugar content", 
            "A natural, eco-friendly Potash solution" 
        },
        HowToUse = "Apply to the soil, either mixed with compost or with irrigation water.",
        Ingredients = "Potassium Mobilizing Biofertilizer (KMB)."
    },
    new Product { 
        Id = 10, 
        Name = "Namo Mycorrhizal Bio Fertilizer (4 Kg)", 
        Description = "A powerful Mycorrhizal Bio Fertilizer that connects with the plant's roots like a superhighway. It helps the plant absorb water and nutrients (especially Phosphorus) from a much larger area, leading to outstanding growth and drought tolerance.", 
        ImageUrl = "/images/microbio.png", // Image for MYCORRHIZAL
        Benefits = new List<string> { 
            "Increases nutrient and water absorption by 10x", 
            "Reduces stress from lack of water", 
            "Develops a massive root system", 
            "Contains Vesicular, Arbuscular, and Mycorrhiza" 
        },
        HowToUse = "Mix with the soil near the root zone during planting or transplanting.",
        Ingredients = "Mycorrhizal Bio Fertilizer (Net Weight 4 Kg)."
    },
    new Product { 
        Id = 11, // Assign a new unique ID
        Name = "Namo Zinc 4+ (Mix Micro Nutrient)", 
        Description = "A Mix Micro Nutrient Fertilizer approved by the Gujarat Government. This formula provides Zinc along with other essential micronutrients (like Iron, Manganese, Copper, etc.) to prevent all major hidden deficiencies. It's an easy way to give your crop a complete micronutrient tonic!", 
        ImageUrl = "/images/zinc4.png", // Image for ZINC 4+
        Benefits = new List<string> { 
            "A complete mix of essential trace elements", 
            "Prevents multiple deficiency symptoms at once", 
            "Crucial for high-quality fruit, flower, and seed formation", 
            "Boosts immunity and overall crop health" 
        },
        HowToUse = "Use as a soil application or as a foliar spray (spraying on leaves) for quick results. Check the label for recommended dosage.",
        Ingredients = "Zinc (Zn) along with other Mix Micronutrients."
    },
        };

        public IActionResult Index()
        {
            return View(ProductList);
        }

        public IActionResult Details(int id)
        {
            var product = ProductList.FirstOrDefault(p => p.Id == id);
            if (product == null) return RedirectToAction("Index");
            return View(product);
        }
    }
}