using Microsoft.AspNetCore.Identity;
using OnlineShop.Models;

namespace OnlineShop.Data
{
    // Fills an empty database with the first data: the administrator, a few customers,
    // the categories, the products and some orders. It runs once, when the site starts (see Program.cs).
    //
    // The pictures and the specifications of the products come from the manufacturers' product sheets
    // in the Open Icecat catalog. The prices, the stock and the customers are sample data.
    public static class DbSeeder
    {
        public static void Seed(ShopDbContext db, string webRootPath)
        {
            // The database already has data: nothing to do
            if (db.Users.Any())
            {
                return;
            }

            // ---------- Roles ----------

            Role adminRole = new Role { Name = Roles.Admin };
            Role customerRole = new Role { Name = Roles.Customer };
            db.Roles.AddRange(adminRole, customerRole);

            // ---------- Users ----------

            User admin = NewUser("Administrator", "admin@technova.com", "Admin123!", adminRole);
            // Three sample customers with realistic names. They own the sample orders below.
            User maya = NewUser("MayaCohen", "maya.cohen@example.com", "Customer123!", customerRole);
            User daniel = NewUser("DanielLevi", "daniel.levi@example.com", "Customer123!", customerRole);
            User noa = NewUser("NoaFriedman", "noa.friedman@example.com", "Customer123!", customerRole);

            db.Users.AddRange(admin, maya, daniel, noa);

            // ---------- Categories ----------

            Category laptops = new Category { Name = "Laptops" };
            Category smartphones = new Category { Name = "Smartphones" };
            Category tablets = new Category { Name = "Tablets" };
            Category audio = new Category { Name = "Audio" };
            Category wearables = new Category { Name = "Wearables" };
            Category gaming = new Category { Name = "Gaming" };
            // Accessories
            Category chargers = new Category { Name = "Chargers" };
            Category cases = new Category { Name = "Cases" };
            Category pens = new Category { Name = "Pens" };

            db.Categories.AddRange(laptops, smartphones, tablets, audio, wearables, gaming, chargers, cases, pens);

            // ---------- Products ----------

            // Sample discounts start yesterday and last 7 days (the first and the last day both count),
            // so they are active when the site is first shown
            DateTime discountStart = DateTime.Today.AddDays(-1);
            DateTime discountEnd = DateTime.Today.AddDays(5);

            List<Product> products = new List<Product>
            {
                // Laptops
                new Product
                {
                    Name = "Samsung Galaxy Book4 15.6\" (Core 5, 8 GB)",
                    Category = laptops,
                    Price = 649m,
                    StockQuantity = 14,
                    ImageUrl = "/images/products/samsung-galaxy-book4-core5.jpg",
                    Description = "Everyday 15.6-inch laptop with a Full HD display, a thin aluminium body and enough power for study, office work and video calls.",
                    Specifications = "Processor: Intel Core 5 120U; RAM: 8 GB; Storage: 512 GB SSD; Display: 15.6-inch Full HD (1920 x 1080) IPS; Graphics: Intel Graphics; Weight: 1.55 kg; Operating system: Windows 11 Home; Battery: 54 Wh"
                },
                new Product
                {
                    Name = "Samsung Galaxy Book4 15.6\" (Core 7, 16 GB)",
                    Category = laptops,
                    Price = 799m,
                    StockQuantity = 9,
                    ImageUrl = "/images/products/samsung-galaxy-book4-core7.jpg",
                    Description = "The stronger Galaxy Book4: an Intel Core 7 processor and 16 GB of memory for many open programs and browser tabs at the same time.",
                    Specifications = "Processor: Intel Core 7 150U; RAM: 16 GB; Storage: 512 GB SSD; Display: 15.6-inch Full HD (1920 x 1080); Graphics: Intel Graphics; Weight: 1.55 kg; Operating system: Windows 11 Pro; Battery: 54 Wh"
                },
                new Product
                {
                    Name = "Samsung Galaxy Book4 360 15.6\"",
                    Category = laptops,
                    Price = 1199m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/samsung-galaxy-book4-360.jpg",
                    Description = "A 2-in-1 laptop: the AMOLED touchscreen folds all the way back and turns the laptop into a tablet. The S Pen is in the box.",
                    Specifications = "Processor: Intel Core 7 150U; RAM: 16 GB; Storage: 1 TB SSD; Display: 15.6-inch Full HD (1920 x 1080) AMOLED touchscreen; Graphics: Intel Graphics; Weight: 1.46 kg; Operating system: Windows 11 Home; Battery: 68 Wh"
                },
                new Product
                {
                    Name = "Samsung Galaxy Book4 Pro 14\"",
                    Category = laptops,
                    Price = 1449m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/samsung-galaxy-book4-pro.jpg",
                    Description = "Light 14-inch laptop for work on the go, with a sharp 120 Hz AMOLED touchscreen and an Intel Core Ultra 7 processor.",
                    Specifications = "Processor: Intel Core Ultra 7 155H; RAM: 16 GB; Storage: 1 TB SSD; Display: 14-inch 2880 x 1800 AMOLED touchscreen, 120 Hz; Graphics: Intel Arc Graphics; Weight: 1.23 kg; Operating system: Windows 11 Home; Battery: 63 Wh"
                },
                new Product
                {
                    Name = "Samsung Galaxy Book4 Ultra 16\"",
                    Category = laptops,
                    Price = 2399m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/samsung-galaxy-book4-ultra.jpg",
                    Description = "The most powerful Galaxy Book: an Intel Core Ultra 9 processor and an NVIDIA GeForce RTX 4070 graphics card for video editing, 3D work and gaming.",
                    Specifications = "Processor: Intel Core Ultra 9 185H; RAM: 32 GB; Storage: 1 TB SSD; Display: 16-inch 2880 x 1800 AMOLED touchscreen; Graphics: NVIDIA GeForce RTX 4070; Weight: 1.86 kg; Operating system: Windows 11 Home; Battery: 76 Wh"
                },
                new Product
                {
                    Name = "Samsung Galaxy Chromebook Go 14\"",
                    Category = laptops,
                    Price = 299m,
                    StockQuantity = 20,
                    ImageUrl = "/images/products/samsung-chromebook-go.jpg",
                    Description = "Simple and affordable 14-inch Chromebook for browsing, documents and online lessons, with a battery that lasts a school day.",
                    Specifications = "Processor: Intel Celeron N4500; RAM: 4 GB; Storage: 32 GB; Display: 14-inch HD (1366 x 768); Graphics: Intel UHD Graphics; Weight: 1.45 kg; Operating system: ChromeOS; Battery: 42.3 Wh, up to 12 hours"
                },

                // Smartphones
                new Product
                {
                    Name = "Samsung Galaxy S24 Ultra (256 GB)",
                    Category = smartphones,
                    Price = 1299m,
                    StockQuantity = 12,
                    ImageUrl = "/images/products/samsung-galaxy-s24-ultra.jpg",
                    Description = "Samsung's top phone, with a titanium frame, a built-in S Pen and a 200 MP main camera.",
                    Specifications = "Processor: Snapdragon 8 Gen 3; RAM: 12 GB; Storage: 256 GB; Display: 6.8-inch 3120 x 1440, 120 Hz; Rear camera: 200 MP; Front camera: 12 MP; Battery: 5000 mAh; Water resistance: IP68; Network: 5G; Weight: 232 g"
                },
                new Product
                {
                    Name = "Samsung Galaxy S24+ (256 GB)",
                    Category = smartphones,
                    Price = 999m,
                    StockQuantity = 10,
                    ImageUrl = "/images/products/samsung-galaxy-s24-plus.jpg",
                    Description = "Large 6.7-inch flagship phone with a very sharp display, a big battery and 12 GB of memory.",
                    Specifications = "Processor: Samsung Exynos 2400; RAM: 12 GB; Storage: 256 GB; Display: 6.7-inch 3120 x 1440, 120 Hz; Rear camera: 50 MP; Front camera: 12 MP; Battery: 4900 mAh; Water resistance: IP68; Network: 5G; Weight: 196 g"
                },
                new Product
                {
                    Name = "Samsung Galaxy S24 (128 GB)",
                    Category = smartphones,
                    Price = 799m,
                    StockQuantity = 17,
                    ImageUrl = "/images/products/samsung-galaxy-s24.jpg",
                    Description = "Compact flagship phone that fits in one hand, with a bright 120 Hz display and wireless charging.",
                    Specifications = "Processor: Samsung Exynos 2400; RAM: 8 GB; Storage: 128 GB; Display: 6.2-inch 2340 x 1080, 120 Hz; Rear camera: 50 MP; Front camera: 12 MP; Battery: 4000 mAh; Water resistance: IP68; Network: 5G; Weight: 167 g; Operating system: Android 14"
                },
                new Product
                {
                    Name = "Samsung Galaxy A55 5G (128 GB)",
                    Category = smartphones,
                    Price = 449m,
                    StockQuantity = 22,
                    ImageUrl = "/images/products/samsung-galaxy-a55.jpg",
                    Description = "Mid-range phone with a metal frame, a 120 Hz AMOLED display and a battery for a full day and more.",
                    Specifications = "Processor: Samsung Exynos; RAM: 8 GB; Storage: 128 GB; Display: 6.6-inch 2340 x 1080 AMOLED, 120 Hz; Rear camera: 50 MP; Front camera: 32 MP; Battery: 5000 mAh; Water resistance: IP67; Network: 5G; Weight: 213 g; Operating system: Android 14"
                },
                new Product
                {
                    Name = "Samsung Galaxy A35 5G (128 GB)",
                    Category = smartphones,
                    Price = 379m,
                    StockQuantity = 25,
                    DiscountPrice = 329m,
                    DiscountStart = discountStart,
                    DiscountEnd = discountEnd,
                    ImageUrl = "/images/products/samsung-galaxy-a35.jpg",
                    Description = "Good-value 5G phone with an AMOLED display, a 50 MP camera and water resistance.",
                    Specifications = "Processor: Samsung Exynos; RAM: 6 GB; Storage: 128 GB; Display: 6.6-inch 2340 x 1080 AMOLED, 120 Hz; Rear camera: 50 MP; Front camera: 13 MP; Battery: 5000 mAh; Water resistance: IP67; Network: 5G; Weight: 209 g; Operating system: Android 14"
                },
                new Product
                {
                    Name = "Samsung Galaxy Z Flip5 (256 GB)",
                    Category = smartphones,
                    Price = 899m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/samsung-galaxy-z-flip5.jpg",
                    Description = "Folding phone that closes to half its size, with a cover screen for messages, music and selfies.",
                    Specifications = "Processor: Snapdragon 8 Gen 2; RAM: 8 GB; Storage: 256 GB; Display: 6.7-inch 2640 x 1080 folding OLED, 120 Hz; Rear camera: 12 MP; Front camera: 10 MP; Battery: 3700 mAh; Water resistance: IPX8; Network: 5G; Weight: 187 g; Operating system: Android 13"
                },
                new Product
                {
                    Name = "Samsung Galaxy Z Fold5 (256 GB)",
                    Category = smartphones,
                    Price = 1599m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/samsung-galaxy-z-fold5.jpg",
                    Description = "A phone that opens into a 7.6-inch tablet, for working with several apps side by side.",
                    Specifications = "Processor: Snapdragon 8 Gen 2; RAM: 12 GB; Storage: 256 GB; Display: 7.6-inch 2176 x 1812 folding OLED, 120 Hz; Rear camera: 50 MP; Front camera: 10 MP; Battery: 4400 mAh; Water resistance: IPX8; Network: 5G; Weight: 253 g; Operating system: Android 13"
                },
                new Product
                {
                    Name = "Sony Xperia 1 VI (256 GB)",
                    Category = smartphones,
                    Price = 1299m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/sony-xperia-1-vi.jpg",
                    Description = "Sony's flagship phone for photography and music lovers, with a 120 Hz OLED display and a large battery.",
                    Specifications = "RAM: 12 GB; Storage: 256 GB; Display: 6.5-inch 2340 x 1080 OLED, 120 Hz; Rear camera: 52 MP; Front camera: 12 MP; Battery: 5000 mAh; Water resistance: IPX5 / IPX8; Network: 5G; Weight: 192 g; Operating system: Android 14"
                },

                // Tablets
                new Product
                {
                    Name = "Samsung Galaxy Tab S9 Ultra 14.6\"",
                    Category = tablets,
                    Price = 1199m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/samsung-galaxy-tab-s9-ultra.jpg",
                    Description = "Huge 14.6-inch tablet for drawing, films and laptop-style work. The S Pen is in the box.",
                    Specifications = "Processor: Snapdragon 8 Gen 2; RAM: 12 GB; Storage: 256 GB; Display: 14.6-inch 2960 x 1848; Battery: 11200 mAh; Weight: 732 g; Operating system: Android 13; Water resistance: IP68"
                },
                new Product
                {
                    Name = "Samsung Galaxy Tab S9+ 12.4\"",
                    Category = tablets,
                    Price = 999m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/samsung-galaxy-tab-s9-plus.jpg",
                    Description = "Fast 12.4-inch tablet with a sharp display, water resistance and the S Pen in the box.",
                    Specifications = "Processor: Snapdragon 8 Gen 2; RAM: 12 GB; Storage: 256 GB; Display: 12.4-inch 2800 x 1752; Battery: 10090 mAh; Weight: 581 g; Operating system: Android 13; Water resistance: IP68"
                },
                new Product
                {
                    Name = "Samsung Galaxy Tab S9 FE 10.9\"",
                    Category = tablets,
                    Price = 449m,
                    StockQuantity = 13,
                    DiscountPrice = 399m,
                    DiscountStart = discountStart,
                    DiscountEnd = discountEnd,
                    ImageUrl = "/images/products/samsung-galaxy-tab-s9-fe.jpg",
                    Description = "The affordable member of the Tab S9 family: a 10.9-inch display, water resistance and the S Pen in the box.",
                    Specifications = "Processor: Samsung Exynos 1380; RAM: 6 GB; Storage: 128 GB; Display: 10.9-inch 2304 x 1440; Battery: 8000 mAh; Weight: 523 g; Operating system: Android 13; Water resistance: IP68"
                },
                new Product
                {
                    Name = "Samsung Galaxy Tab A9+ 11\"",
                    Category = tablets,
                    Price = 219m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/samsung-galaxy-tab-a9-plus.jpg",
                    Description = "Family tablet with an 11-inch display for videos, reading and children's apps.",
                    Specifications = "Processor: Snapdragon 695; RAM: 4 GB; Storage: 64 GB; Display: 11-inch 1920 x 1200; Battery: 7040 mAh; Weight: 480 g; Operating system: Android 13"
                },

                // Audio
                new Product
                {
                    Name = "Sony WH-1000XM5",
                    Category = audio,
                    Price = 399m,
                    StockQuantity = 15,
                    ImageUrl = "/images/products/sony-wh-1000xm5.jpg",
                    Description = "Sony's best over-ear headphones, with industry-leading noise cancelling and very clear calls.",
                    Specifications = "Type: Over-ear wireless headphones; Noise cancelling: Yes; Battery life: up to 30 hours; Bluetooth: 5.2; Weight: 250 g; Fast charging: Yes"
                },
                new Product
                {
                    Name = "Sony WH-1000XM4",
                    Category = audio,
                    Price = 279m,
                    StockQuantity = 11,
                    ImageUrl = "/images/products/sony-wh-1000xm4.jpg",
                    Description = "The previous generation of Sony's noise-cancelling headphones: almost the same quiet, for a lower price, and they fold into a small case.",
                    Specifications = "Type: Over-ear wireless headphones; Noise cancelling: Yes; Battery life: up to 30 hours; Bluetooth: 5.0; Weight: 254 g"
                },
                new Product
                {
                    Name = "Sony WH-CH720N",
                    Category = audio,
                    Price = 149m,
                    StockQuantity = 19,
                    ImageUrl = "/images/products/sony-wh-ch720n.jpg",
                    Description = "Light noise-cancelling headphones for every day, comfortable for long hours of listening.",
                    Specifications = "Type: Over-ear wireless headphones; Noise cancelling: Yes; Battery life: up to 35 hours; Bluetooth: 5.2; Weight: 192 g; Fast charging: Yes"
                },
                new Product
                {
                    Name = "Sony WF-1000XM5",
                    Category = audio,
                    Price = 299m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/sony-wf-1000xm5.jpg",
                    Description = "Small true wireless earbuds with strong noise cancelling and a wireless charging case.",
                    Specifications = "Type: True wireless earbuds; Noise cancelling: Yes; Battery life: up to 8 hours, 24 hours with the case; Bluetooth: 5.3; Water resistance: IPX4; Wireless charging: Yes"
                },
                new Product
                {
                    Name = "Samsung Galaxy Buds3 Pro",
                    Category = audio,
                    Price = 249m,
                    StockQuantity = 16,
                    ImageUrl = "/images/products/samsung-galaxy-buds3-pro.jpg",
                    Description = "Samsung's top earbuds, with active noise cancelling and a design with a short stem for easy control.",
                    Specifications = "Type: True wireless earbuds; Noise cancelling: Yes; Bluetooth: 5.4; Water resistance: IP57; Wireless charging: Yes"
                },
                new Product
                {
                    Name = "Samsung Galaxy Buds FE",
                    Category = audio,
                    Price = 99m,
                    StockQuantity = 28,
                    ImageUrl = "/images/products/samsung-galaxy-buds-fe.jpg",
                    Description = "Affordable earbuds with active noise cancelling and a secure, comfortable fit.",
                    Specifications = "Type: True wireless earbuds; Noise cancelling: Yes; Battery life: up to 30 hours with the case; Bluetooth: 5.2; Water resistance: IPX2; Weight: 5.6 g per earbud"
                },
                new Product
                {
                    Name = "JBL Flip 6",
                    Category = audio,
                    Price = 129m,
                    StockQuantity = 34,
                    DiscountPrice = 99m,
                    DiscountStart = discountStart,
                    DiscountEnd = discountEnd,
                    ImageUrl = "/images/products/jbl-flip-6.jpg",
                    Description = "Portable waterproof speaker with strong, clear sound, in a size that fits a bottle holder.",
                    Specifications = "Type: Portable Bluetooth speaker; Power: 20 W; Battery life: up to 12 hours; Water resistance: IP67; Bluetooth: 5.1; Weight: 550 g"
                },
                new Product
                {
                    Name = "JBL Charge 5",
                    Category = audio,
                    Price = 179m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/jbl-charge-5.jpg",
                    Description = "Bigger portable speaker with deep bass, 20 hours of music and a USB port that charges your phone.",
                    Specifications = "Type: Portable Bluetooth speaker; Power: 30 W; Battery life: up to 20 hours; Water resistance: IP67; Bluetooth: 5.1; Weight: 960 g"
                },
                new Product
                {
                    Name = "JBL Go 4",
                    Category = audio,
                    Price = 49m,
                    StockQuantity = 40,
                    ImageUrl = "/images/products/jbl-go-4.jpg",
                    Description = "Pocket-size speaker with a loop for hanging on a bag, waterproof and dustproof.",
                    Specifications = "Type: Portable Bluetooth speaker; Power: 4.2 W; Battery life: up to 7 hours; Water resistance: IP67; Bluetooth: 5.3; Weight: 190 g"
                },
                new Product
                {
                    Name = "JBL PartyBox 110",
                    Category = audio,
                    Price = 399m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/jbl-partybox-110.jpg",
                    Description = "Party speaker with 160 W of sound, a light show that follows the music, and inputs for a microphone and a guitar.",
                    Specifications = "Type: Party speaker; Power: 160 W; Battery life: up to 12 hours; Water resistance: IPX4 (splash proof); Bluetooth: 5.1; Weight: 10.8 kg"
                },

                // Wearables
                new Product
                {
                    Name = "Samsung Galaxy Watch Ultra (47 mm)",
                    Category = wearables,
                    Price = 649m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/samsung-galaxy-watch-ultra.jpg",
                    Description = "Samsung's toughest smartwatch, for outdoor sports: a titanium case, precise GPS and a large battery.",
                    Specifications = "Display: 1.5-inch AMOLED, 480 x 480; Battery: 590 mAh; Water resistance: IP68; GPS: Yes; Heart rate monitor: Yes; Mobile network: 4G; Operating system: Wear OS; Weight: 60.5 g"
                },
                new Product
                {
                    Name = "Samsung Galaxy Watch7 (44 mm)",
                    Category = wearables,
                    Price = 329m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/samsung-galaxy-watch7.jpg",
                    Description = "Everyday smartwatch that follows sleep, heart rate and workouts, and shows calls and messages.",
                    Specifications = "Display: 1.5-inch AMOLED, 480 x 480; Battery: 425 mAh; Water resistance: IP68; GPS: Yes; Heart rate monitor: Yes; Operating system: Wear OS; Weight: 33.8 g"
                },
                new Product
                {
                    Name = "Samsung Galaxy Watch6 Classic (47 mm)",
                    Category = wearables,
                    Price = 399m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/samsung-galaxy-watch6-classic.jpg",
                    Description = "Smartwatch with a classic look and a rotating bezel for moving between screens.",
                    Specifications = "Battery: 425 mAh, up to 40 hours; Water resistance: IP68; Heart rate monitor: Yes; Operating system: Wear OS; Weight: 59 g"
                },
                new Product
                {
                    Name = "Samsung Galaxy Watch FE (40 mm)",
                    Category = wearables,
                    Price = 199m,
                    StockQuantity = 21,
                    DiscountPrice = 169m,
                    DiscountStart = discountStart,
                    DiscountEnd = discountEnd,
                    ImageUrl = "/images/products/samsung-galaxy-watch-fe.jpg",
                    Description = "The affordable Galaxy Watch: a small, light smartwatch with GPS and health tracking.",
                    Specifications = "Display: 1.2-inch AMOLED, 396 x 396; Battery: 247 mAh, up to 40 hours; GPS: Yes; Heart rate monitor: Yes; Operating system: Wear OS; Weight: 26.6 g"
                },
                new Product
                {
                    Name = "Samsung Galaxy Fit3",
                    Category = wearables,
                    Price = 59m,
                    StockQuantity = 30,
                    ImageUrl = "/images/products/samsung-galaxy-fit3.jpg",
                    Description = "Slim fitness band with a large display and a battery that lasts up to 13 days.",
                    Specifications = "Display: 1.6-inch AMOLED, 256 x 402; Battery: 208 mAh, up to 13 days; Water resistance: IP68; Heart rate monitor: Yes; Weight: 18.5 g"
                },
                new Product
                {
                    Name = "Samsung Galaxy Ring",
                    Category = wearables,
                    Price = 399m,
                    StockQuantity = 0,
                    ImageUrl = "/images/products/samsung-galaxy-ring.jpg",
                    Description = "Smart ring that follows sleep, heart rate and activity all day, without a screen.",
                    Specifications = "Type: Smart ring; Battery: up to 7 days; Water resistance: IP68; Heart rate monitor: Yes; Wireless charging: Yes; Weight: 2.8 g"
                },

                // Gaming
                new Product
                {
                    Name = "Sony PlayStation 5",
                    Category = gaming,
                    Price = 499m,
                    StockQuantity = 9,
                    ImageUrl = "/images/products/sony-playstation-5.jpg",
                    Description = "Sony's game console with very short loading times, 4K games and the DualSense wireless controller in the box.",
                    Specifications = "Type: Home game console; Processor: AMD Ryzen Zen 2; Memory: 16 GB; Storage: 825 GB SSD; Bluetooth: 5.1; Weight: 4.5 kg"
                },
                new Product
                {
                    Name = "Sony DualSense Wireless Controller",
                    Category = gaming,
                    Price = 69m,
                    StockQuantity = 26,
                    ImageUrl = "/images/products/sony-dualsense.jpg",
                    Description = "The PlayStation 5 controller, with haptic feedback and adaptive triggers that let you feel the game.",
                    Specifications = "Type: Wireless game controller; Platform: PlayStation 5; Connection: Bluetooth 5.1; Weight: 280 g"
                },
                new Product
                {
                    Name = "Nintendo Switch OLED Model",
                    Category = gaming,
                    Price = 349m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/nintendo-switch-oled.jpg",
                    Description = "Console for the TV and for the road, with a bright 7-inch OLED screen and two Joy-Con controllers.",
                    Specifications = "Type: Hybrid game console; Display: 7-inch OLED touchscreen, 1280 x 720; Battery life: up to 9 hours; Battery: 4310 mAh; Charging time: 3 hours"
                },
                new Product
                {
                    Name = "Nintendo Switch Lite",
                    Category = gaming,
                    Price = 199m,
                    StockQuantity = 15,
                    DiscountPrice = 179m,
                    DiscountStart = discountStart,
                    DiscountEnd = discountEnd,
                    ImageUrl = "/images/products/nintendo-switch-lite.jpg",
                    Description = "Small and light console for handheld play only, with the controls built in.",
                    Specifications = "Type: Handheld game console; Display: 5.5-inch touchscreen, 1280 x 720; Battery life: up to 7 hours; Battery: 3570 mAh; Weight: 450 g"
                },
                new Product
                {
                    Name = "Nintendo Switch Pro Controller",
                    Category = gaming,
                    Price = 69m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/nintendo-switch-pro-controller.jpg",
                    Description = "Full-size controller for long Nintendo Switch sessions on the TV, with a 40-hour battery.",
                    Specifications = "Type: Wireless game controller; Platform: Nintendo Switch; Connection: Bluetooth; Battery life: up to 40 hours; Weight: 246 g"
                },
                new Product
                {
                    Name = "Sony INZONE H9 Gaming Headset",
                    Category = gaming,
                    Price = 299m,
                    StockQuantity = 1,
                    ImageUrl = "/images/products/sony-inzone-h9.jpg",
                    Description = "Wireless gaming headset with noise cancelling and a flip-up microphone, made for PC and PlayStation 5.",
                    Specifications = "Type: Wireless gaming headset; Noise cancelling: Yes; Bluetooth: 5.0; Weight: 335 g"
                },

                // Chargers and power banks
                new Product
                {
                    Name = "Samsung 25W Fast Charger (USB-C)",
                    Category = chargers,
                    Price = 19m,
                    StockQuantity = 40,
                    ImageUrl = "/images/products/samsung-25w-charger.jpg",
                    Description = "Small wall charger with one USB-C port and Super Fast Charging for Galaxy phones and tablets.",
                    Specifications = "Type: Wall charger; Maximum power: 25 W; Ports: 1 x USB Type-C; Fast charging: Super Fast Charging; USB Power Delivery: 3.0; Input voltage: 100-240 V; Weight: 51.6 g; Colour: Black"
                },
                new Product
                {
                    Name = "Samsung 45W Fast Charger with Cable",
                    Category = chargers,
                    Price = 49m,
                    StockQuantity = 25,
                    ImageUrl = "/images/products/samsung-45w-charger.jpg",
                    Description = "Stronger wall charger for big phones, tablets and small laptops. It comes with a 1.8 m USB-C cable.",
                    Specifications = "Type: Wall charger; Maximum power: 45 W; Ports: 1 x USB Type-C; Fast charging: Super Fast Charging 2.0; USB Power Delivery: 3.0; Cable length: 1.8 m; Input voltage: 100-240 V; Weight: 95 g; Colour: Black"
                },
                new Product
                {
                    Name = "Samsung Wireless Charger Pad 15W",
                    Category = chargers,
                    Price = 39m,
                    StockQuantity = 18,
                    ImageUrl = "/images/products/samsung-wireless-charger-pad.jpg",
                    Description = "Flat wireless pad: put the phone on it and it charges, with no cable to plug in.",
                    Specifications = "Type: Wireless charging pad; Maximum power: 15 W; Works with: Smartphones; Width: 91 mm; Height: 91 mm; Depth: 18.3 mm; Weight: 100 g; Colour: Grey"
                },
                new Product
                {
                    Name = "Samsung Wireless Charger Duo 15W",
                    Category = chargers,
                    Price = 69m,
                    StockQuantity = 12,
                    ImageUrl = "/images/products/samsung-wireless-charger-duo.jpg",
                    Description = "Wireless pad with two places: one for the phone and one for a Galaxy Watch or earbuds.",
                    Specifications = "Type: Wireless charging pad for two devices; Maximum power: 15 W; Works with: Smartphones, smartwatches, earbuds; Ports: 1 x USB Type-C; Fast charging: Yes; Width: 156 mm; Weight: 170 g; Colour: Grey"
                },
                new Product
                {
                    Name = "Samsung Power Bank 10,000 mAh (25W)",
                    Category = chargers,
                    Price = 39m,
                    DiscountPrice = 33m,
                    DiscountStart = discountStart,
                    DiscountEnd = discountEnd,
                    StockQuantity = 30,
                    ImageUrl = "/images/products/samsung-power-bank-10000.jpg",
                    Description = "Pocket battery that charges two devices at the same time, with a short USB-C cable in the box.",
                    Specifications = "Battery capacity: 10000 mAh; Total output power: 25 W; Ports: 2 x USB Type-C; Devices at the same time: 2; Fast charging: Yes; USB Power Delivery: Yes; Weight: 210 g; In the box: Battery pack, USB-C to USB-C cable; Colour: Beige"
                },
                new Product
                {
                    Name = "Samsung Power Bank 20,000 mAh (45W)",
                    Category = chargers,
                    Price = 59m,
                    StockQuantity = 16,
                    ImageUrl = "/images/products/samsung-power-bank-20000.jpg",
                    Description = "Large battery for trips: three USB-C ports and up to 45 W, enough for a tablet too.",
                    Specifications = "Battery capacity: 20000 mAh; USB Power Delivery: up to 45 W; Ports: 3 x USB Type-C; Devices at the same time: 3; Fast charging: Power Delivery 3.0, Quick Charge 2.0; LED indicators: Yes; Weight: 402 g; In the box: Battery pack, USB-C to USB-C cable; Colour: Beige"
                },
                new Product
                {
                    Name = "Samsung USB-C to USB-C Cable 1.8 m (5A)",
                    Category = chargers,
                    Price = 15m,
                    StockQuantity = 60,
                    ImageUrl = "/images/products/samsung-usb-c-cable.jpg",
                    Description = "Long USB-C cable that carries up to 5 A, made for 45 W fast charging.",
                    Specifications = "Connectors: USB-C to USB-C; Cable length: 1.8 m; Maximum current: 5 A; Weight: 57 g; Colour: Black"
                },

                // Cases and covers
                new Product
                {
                    Name = "Samsung Smart View Wallet Case for Galaxy S24",
                    Category = cases,
                    Price = 39m,
                    StockQuantity = 22,
                    ImageUrl = "/images/products/samsung-smart-view-case-s24.jpg",
                    Description = "Flip cover with a small window that shows the clock and notifications, and a pocket for one card.",
                    Specifications = "Fits: Galaxy S24; Case type: Wallet case; Card pockets: 1; Protection: Scratch resistant; Weight: 58 g; Colour: Black"
                },
                new Product
                {
                    Name = "Samsung Smart View Wallet Case for Galaxy S24 Ultra",
                    Category = cases,
                    Price = 44m,
                    StockQuantity = 15,
                    ImageUrl = "/images/products/samsung-smart-view-case-s24-ultra.jpg",
                    Description = "Flip cover for the S24 Ultra with a window for the clock and notifications.",
                    Specifications = "Fits: Galaxy S24 Ultra; Case type: Flip cover; Protection: Scratch resistant; Weight: 74 g; Colour: Black"
                },
                new Product
                {
                    Name = "Samsung Clear Case for Galaxy S24 Ultra",
                    Category = cases,
                    Price = 24m,
                    StockQuantity = 35,
                    ImageUrl = "/images/products/samsung-clear-case-s24-ultra.jpg",
                    Description = "Thin transparent case that protects the phone and keeps its colour visible.",
                    Specifications = "Fits: Galaxy S24 Ultra; Case type: Back cover; Material: Silicone; Protection: Scratch resistant; Weight: 40 g; Colour: Transparent"
                },
                new Product
                {
                    Name = "Samsung Slim S Pen Case for Galaxy Z Fold5",
                    Category = cases,
                    Price = 89m,
                    StockQuantity = 8,
                    ImageUrl = "/images/products/samsung-s-pen-case-z-fold5.jpg",
                    Description = "Slim case for the Z Fold5 with a place for the S Pen on the back. The S Pen is in the box.",
                    Specifications = "Fits: Galaxy Z Fold5; Case type: Back cover; Protection: Bump resistant, Scratch resistant; In the box: Slim S Pen Case, S Pen; Colour: Black"
                },
                new Product
                {
                    Name = "Samsung Smart Book Cover for Galaxy Tab S9",
                    Category = cases,
                    Price = 79m,
                    StockQuantity = 14,
                    ImageUrl = "/images/products/samsung-book-cover-tab-s9.jpg",
                    Description = "Cover that protects both sides of the tablet and folds into a stand for watching and typing.",
                    Specifications = "Fits: Galaxy Tab S9, Galaxy Tab S9 FE; Screen size: 11 inch; Stand mode: Yes; Protection: Bump resistant, Scratch resistant; Weight: 342 g; Colour: Black"
                },
                new Product
                {
                    Name = "Samsung Smart Book Cover for Galaxy Tab S9+",
                    Category = cases,
                    Price = 89m,
                    StockQuantity = 10,
                    ImageUrl = "/images/products/samsung-book-cover-tab-s9-plus.jpg",
                    Description = "The Smart Book Cover in the 12.4-inch size, with the same folding stand.",
                    Specifications = "Fits: Galaxy Tab S9+, Galaxy Tab S9 FE+; Screen size: 12.4 inch; Stand mode: Yes; Protection: Bump resistant, Scratch resistant; Weight: 432 g; Colour: Black"
                },
                new Product
                {
                    Name = "Samsung Book Cover Keyboard for Galaxy Tab S9",
                    Category = cases,
                    Price = 199m,
                    StockQuantity = 6,
                    ImageUrl = "/images/products/samsung-keyboard-cover-tab-s9.jpg",
                    Description = "Cover with a keyboard and a trackpad that turns the Galaxy Tab S9 into a small laptop.",
                    Specifications = "Fits: Galaxy Tab S9; Screen size: 11 inch; Pointing device: Trackpad; Numeric keypad: No; Largest angle: 150 degrees; Colour: Black"
                },

                // S Pen stylus pens
                new Product
                {
                    Name = "Samsung S Pen for Galaxy S24 Ultra",
                    Category = pens,
                    Price = 49m,
                    StockQuantity = 20,
                    ImageUrl = "/images/products/samsung-s-pen-s24-ultra.jpg",
                    Description = "Replacement S Pen that fits inside the Galaxy S24 Ultra.",
                    Specifications = "Fits: Galaxy S24 Ultra; Length: 104.6 mm; Weight: 3.04 g; Colour: Black"
                },
                new Product
                {
                    Name = "Samsung S Pen for Galaxy Tab S9",
                    Category = pens,
                    Price = 59m,
                    StockQuantity = 17,
                    ImageUrl = "/images/products/samsung-s-pen-tab-s9.jpg",
                    Description = "Water-resistant S Pen for writing and drawing on the Galaxy Tab S9 tablets, with remote and gesture control.",
                    Specifications = "Works with: Tablets; Features: S Pen writing, Remote and gesture control, IP68 water resistant; Length: 145 mm; Weight: 8.75 g; Colour: Black"
                },
                new Product
                {
                    Name = "Samsung S Pen Pro",
                    Category = pens,
                    Price = 99m,
                    StockQuantity = 9,
                    ImageUrl = "/images/products/samsung-s-pen-pro.jpg",
                    Description = "Full-size S Pen with Bluetooth and its own battery, for Galaxy phones, tablets and laptops that support the S Pen.",
                    Specifications = "Works with: Galaxy devices that support the S Pen; Bluetooth: Yes; Battery life: 384 hours; Battery capacity: 30 mAh; Length: 171 mm; Weight: 13.8 g; Colour: Black"
                },
                new Product
                {
                    Name = "Samsung S Pen Fold Edition for Galaxy Z Fold5",
                    Category = pens,
                    Price = 54m,
                    StockQuantity = 11,
                    ImageUrl = "/images/products/samsung-s-pen-fold5.jpg",
                    Description = "Thin S Pen with a soft 1.5 mm tip, made for the folding screen of the Galaxy Z Fold5.",
                    Specifications = "Fits: Galaxy Z Fold5; Tip diameter: 1.5 mm; Weight: 3.11 g; Colour: Black"
                },
            };

            // More pictures: next to "name.jpg" the folder may hold "name-2.jpg", "name-3.jpg" and so on
            foreach (Product product in products)
            {
                for (int number = 2; number <= 6; number++)
                {
                    string address = product.ImageUrl.Replace(".jpg", "-" + number + ".jpg");

                    if (File.Exists(webRootPath + address))
                    {
                        product.MoreImages.Add(new ProductImage { ImageUrl = address });
                    }
                }
            }

            db.Products.AddRange(products);

            // ---------- Orders of the sample customers (they give the "popularity" sorting something to sort by) ----------

            db.Orders.Add(NewOrder(maya, DateTime.Now.AddDays(-20), OrderStatus.Delivered,
                Find(products, "Sony WH-1000XM5"), 1, Find(products, "JBL Flip 6"), 1));

            db.Orders.Add(NewOrder(maya, DateTime.Now.AddDays(-3), OrderStatus.Shipped,
                Find(products, "Samsung Galaxy S24 (128 GB)"), 1, null, 0));

            db.Orders.Add(NewOrder(daniel, DateTime.Now.AddDays(-40), OrderStatus.Delivered,
                Find(products, "Sony WH-1000XM5"), 2, Find(products, "Samsung Galaxy Book4 15.6\" (Core 7, 16 GB)"), 1));

            db.Orders.Add(NewOrder(daniel, DateTime.Now.AddDays(-1), OrderStatus.Processing,
                Find(products, "Nintendo Switch OLED Model"), 1, Find(products, "Nintendo Switch Pro Controller"), 2));

            // ---------- Sample searches (they give the "Most searched" tile of the home page a product to show) ----------

            Find(products, "Sony PlayStation 5").SearchCount = 6;
            Find(products, "Samsung Galaxy S24 Ultra (256 GB)").SearchCount = 4;
            Find(products, "Sony WH-1000XM5").SearchCount = 3;

            db.SaveChanges();
        }

        // ---------- Helpers ----------

        private static User NewUser(string fullName, string email, string password, Role role)
        {
            User user = new User
            {
                FullName = fullName,
                Email = email,
                Role = role,
                RegisteredAt = DateTime.Now.AddDays(-60)
            };

            // Only the hash of the password is saved
            user.PasswordHash = new PasswordHasher<User>().HashPassword(user, password);
            return user;
        }

        private static Product Find(List<Product> products, string name)
        {
            return products.First(p => p.Name == name);
        }

        // An order with one or two products, at the regular prices
        private static Order NewOrder(User customer, DateTime date, OrderStatus status,
                                      Product first, int firstQuantity, Product? second, int secondQuantity)
        {
            Order order = new Order
            {
                User = customer,
                CreatedAt = date,
                Status = status,
                CheckoutId = Guid.NewGuid().ToString()
            };

            order.Items.Add(new OrderItem
            {
                Product = first,
                ProductName = first.Name,
                Quantity = firstQuantity,
                OriginalPrice = first.Price,
                UnitPrice = first.Price
            });

            if (second != null)
            {
                order.Items.Add(new OrderItem
                {
                    Product = second,
                    ProductName = second.Name,
                    Quantity = secondQuantity,
                    OriginalPrice = second.Price,
                    UnitPrice = second.Price
                });
            }

            order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);
            return order;
        }
    }
}
