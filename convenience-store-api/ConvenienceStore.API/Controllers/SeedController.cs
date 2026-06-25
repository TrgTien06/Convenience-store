using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Infrastructure.Data;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeedController : ControllerBase
{
    private readonly AppDbContext _db;

    public SeedController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost("all")]
    public async Task<IActionResult> SeedAll()
    {
        try
        {
            // Check if already seeded
            var productCount = await _db.Database.ExecuteSqlRawAsync(
                "SELECT COUNT(*) FROM PRODUCTS");
            var countResult = await _db.Products.CountAsync();

            if (countResult > 5)
                return Ok(new { success = true, message = $"Du lieu da duoc seed truoc do ({countResult} san pham)" });

            // Clear change tracker
            _db.ChangeTracker.Clear();

            // Delete existing products (if any <= 5)
            await _db.Database.ExecuteSqlRawAsync("DELETE FROM PRODUCTS");

            // Check categories
            var catCount = await _db.Categories.AsNoTracking().CountAsync();

            if (catCount == 0)
            {
                // Insert categories via raw SQL
                await _db.Database.ExecuteSqlRawAsync(@"
                    INSERT INTO CATEGORIES (NAME, IS_PERISHABLE, ALLOW_RETURN) VALUES ('Nuoc giai khat', 'N', 'Y');
                    INSERT INTO CATEGORIES (NAME, IS_PERISHABLE, ALLOW_RETURN) VALUES ('Banh keo', 'N', 'Y');
                    INSERT INTO CATEGORIES (NAME, IS_PERISHABLE, ALLOW_RETURN) VALUES ('Mi - Chao - Pho', 'N', 'Y');
                    INSERT INTO CATEGORIES (NAME, IS_PERISHABLE, ALLOW_RETURN) VALUES ('Sua - Sua chua', 'Y', 'N');
                    INSERT INTO CATEGORIES (NAME, IS_PERISHABLE, ALLOW_RETURN) VALUES ('Do an nhanh', 'Y', 'N');
                    INSERT INTO CATEGORIES (NAME, IS_PERISHABLE, ALLOW_RETURN) VALUES ('Do dung ca nhan', 'N', 'Y');
                    INSERT INTO CATEGORIES (NAME, IS_PERISHABLE, ALLOW_RETURN) VALUES ('Van phong pham', 'N', 'Y');
                    INSERT INTO CATEGORIES (NAME, IS_PERISHABLE, ALLOW_RETURN) VALUES ('Do uong co con', 'N', 'Y');
                ");
            }

            // Get category IDs
            _db.ChangeTracker.Clear();
            var allCats = await _db.Categories.AsNoTracking().ToListAsync();
            var catDict = allCats.ToDictionary(c => c.Name, c => c.CategoryId);

            // Build product INSERT SQL
            var productData = new List<(string sku, string name, string category, decimal price, decimal cost, string unit, string desc)>
            {
                ("NGK-001", "Coca Cola lon 330ml", "Nuoc giai khat", 12000, 8500, "Lon", "Nuoc ngot Coca Cola lon 330ml"),
                ("NGK-002", "Pepsi lon 330ml", "Nuoc giai khat", 11000, 8000, "Lon", "Nuoc ngot Pepsi lon 330ml"),
                ("NGK-003", "7Up lon 330ml", "Nuoc giai khat", 11000, 8000, "Lon", "Nuoc ngot 7Up lon 330ml"),
                ("NGK-004", "Nuoc suoi Aquafina 500ml", "Nuoc giai khat", 6000, 3500, "Chai", "Nuoc tinh khiet Aquafina 500ml"),
                ("NGK-005", "Tra xanh 0 do 500ml", "Nuoc giai khat", 10000, 7000, "Chai", "Tra xanh khong do 500ml"),
                ("NGK-006", "Red Bull 250ml", "Nuoc giai khat", 15000, 11000, "Lon", "Nuoc tang luc Red Bull 250ml"),
                ("NGK-007", "Sting dau 330ml", "Nuoc giai khat", 10000, 7000, "Chai", "Nuoc tang luc Sting vi dau"),
                ("NGK-008", "C2 chanh 455ml", "Nuoc giai khat", 10000, 7000, "Chai", "Tra C2 vi chanh 455ml"),

                ("BK-001", "Banh Oreo 133g", "Banh keo", 22000, 16000, "Goi", "Banh quy Oreo socola 133g"),
                ("BK-002", "Snack Lays 95g", "Banh keo", 18000, 13000, "Goi", "Snack khoai tay Lays 95g"),
                ("BK-003", "Keo Mentos 37g", "Banh keo", 8000, 5500, "Thoi", "Keo Mentos bac ha 37g"),
                ("BK-004", "Socola KitKat 2F", "Banh keo", 12000, 8500, "Thanh", "Socola KitKat 2 ngon"),
                ("BK-005", "Banh Chocopie 6 cai", "Banh keo", 28000, 20000, "Hop", "Banh Chocopie hop 6 cai"),
                ("BK-006", "Snack Oishi tom 40g", "Banh keo", 7000, 4500, "Goi", "Snack Oishi vi tom 40g"),

                ("MI-001", "Mi Hao Hao tom chua cay", "Mi - Chao - Pho", 5000, 3500, "Goi", "Mi Hao Hao tom chua cay 75g"),
                ("MI-002", "Mi 3 Mien tom chua cay", "Mi - Chao - Pho", 5000, 3500, "Goi", "Mi 3 Mien tom chua cay"),
                ("MI-003", "Pho bo Vifon", "Mi - Chao - Pho", 8000, 5500, "Goi", "Pho bo Vifon 65g"),
                ("MI-004", "Mi Omachi xot bo ham", "Mi - Chao - Pho", 7000, 5000, "Goi", "Mi Omachi xot bo ham 80g"),
                ("MI-005", "Chao Cay Thi ga", "Mi - Chao - Pho", 12000, 8500, "Goi", "Chao Cay Thi vi ga 50g"),

                ("SUA-001", "Sua tuoi TH True Milk 180ml", "Sua - Sua chua", 8000, 6000, "Hop", "Sua tuoi tiet trung TH 180ml"),
                ("SUA-002", "Sua dau nanh Fami 200ml", "Sua - Sua chua", 7000, 5000, "Hop", "Sua dau nanh Fami 200ml"),
                ("SUA-003", "Sua chua Vinamilk 100g", "Sua - Sua chua", 6000, 4000, "Hop", "Sua chua Vinamilk co duong"),
                ("SUA-004", "Sua Milo 180ml", "Sua - Sua chua", 8000, 6000, "Hop", "Sua lua mach Milo 180ml"),
                ("SUA-005", "Yakult 5 chai", "Sua - Sua chua", 22000, 16000, "Loc", "Sua len men Yakult loc 5 chai"),

                ("DAN-001", "Xuc xich CP 40g", "Do an nhanh", 8000, 5500, "Cay", "Xuc xich CP 40g"),
                ("DAN-002", "Banh mi que pho mai", "Do an nhanh", 15000, 10000, "Cai", "Banh mi que nhan pho mai"),
                ("DAN-003", "Com cuon rong bien", "Do an nhanh", 25000, 18000, "Hop", "Com cuon rong bien GS25"),
                ("DAN-004", "Sandwich trung", "Do an nhanh", 20000, 14000, "Cai", "Sandwich trung GS25"),
                ("DAN-005", "Tokbokki han quoc", "Do an nhanh", 35000, 25000, "Hop", "Tokbokki sot cay han quoc"),
                ("DAN-006", "Ga ran 1 mieng", "Do an nhanh", 29000, 20000, "Cai", "Ga ran gion 1 mieng"),

                ("CN-001", "Kem danh rang PS 100g", "Do dung ca nhan", 18000, 13000, "Tuyp", "Kem danh rang PS bac ha 100g"),
                ("CN-002", "Dau goi Clear 140ml", "Do dung ca nhan", 35000, 25000, "Chai", "Dau goi Clear mat lanh 140ml"),
                ("CN-003", "Sua tam Lifebuoy 250ml", "Do dung ca nhan", 42000, 30000, "Chai", "Sua tam Lifebuoy 250ml"),
                ("CN-004", "Khan giay Pulppy 100 to", "Do dung ca nhan", 15000, 10000, "Goi", "Khan giay Pulppy 100 to"),
                ("CN-005", "Ban chai Colgate", "Do dung ca nhan", 12000, 8000, "Cai", "Ban chai Colgate Slim Soft"),

                ("VP-001", "But bi Thien Long TL-027", "Van phong pham", 5000, 3000, "Cay", "But bi Thien Long xanh"),
                ("VP-002", "Vo 96 trang", "Van phong pham", 8000, 5500, "Cuon", "Vo 96 trang ke ngang"),
                ("VP-003", "Keo dan UHU 8ml", "Van phong pham", 10000, 7000, "Tuyp", "Keo dan UHU 8ml"),
                ("VP-004", "But chi 2B", "Van phong pham", 3000, 1800, "Cay", "But chi 2B Thien Long"),
                ("VP-005", "Tay 2B", "Van phong pham", 3000, 1800, "Cai", "Tay 2B Thien Long"),

                ("BIA-001", "Bia Tiger lon 330ml", "Do uong co con", 15000, 11000, "Lon", "Bia Tiger lon 330ml"),
                ("BIA-002", "Bia Heineken lon 330ml", "Do uong co con", 18000, 13000, "Lon", "Bia Heineken lon 330ml"),
                ("BIA-003", "Bia Saigon Special 330ml", "Do uong co con", 14000, 10000, "Lon", "Bia Saigon Special lon 330ml"),
                ("BIA-004", "Bia 333 lon 330ml", "Do uong co con", 12000, 8500, "Lon", "Bia 333 lon 330ml"),
                ("BIA-005", "Ruou vang Chile 750ml", "Do uong co con", 250000, 180000, "Chai", "Ruou vang do Chile 750ml"),
            };

            // Build and execute INSERT statements one by one
            int created = 0;
            foreach (var (sku, name, category, price, cost, unit, desc) in productData)
            {
                if (!catDict.ContainsKey(category)) continue;
                var catId = catDict[category];

                var sql = $@"INSERT INTO PRODUCTS (SKU, NAME, CATEGORY_ID, UNIT_PRICE, COST_PRICE, UNIT, DESCRIPTION, IS_ACTIVE) 
                             VALUES ('{sku}', N'{name.Replace("'", "''")}', {catId}, {price}, {cost}, N'{unit}', N'{desc.Replace("'", "''")}', 'Y')";

                await _db.Database.ExecuteSqlRawAsync(sql);
                created++;
            }

            return Ok(new
            {
                success = true,
                message = "Seed thanh cong!",
                categoriesCreated = catCount == 0 ? 8 : 0,
                productsCreated = created
            });
        }
        catch (Exception ex)
        {
            var fullError = ex.InnerException != null
                ? $"{ex.Message} | Inner: {ex.InnerException.Message}"
                : ex.Message;
            return BadRequest(new { success = false, message = fullError });
        }
    }
}
