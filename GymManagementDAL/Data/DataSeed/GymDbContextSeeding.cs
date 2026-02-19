using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using System.Text.Json;


namespace GymManagementDAL.Data.DataSeed;

public static class GymDbContextSeeding
{
    public static bool SeedData(GymDbContext dbContext)
    {
        try
        {
            var HasPlans = dbContext.Plans.Any();
            var HasCategories = dbContext.Categories.Any();
            if (!HasPlans)
            {
                var Plans = LoadDataFromJsonFile<Plan>("Plans.json");
                if (Plans.Any())
                {
                    dbContext.Plans.AddRange(Plans);
                }
            }
            if (!HasCategories)
            {
                var Categories = LoadDataFromJsonFile<Category>("Categories.json");
                if (Categories.Any())
                {
                    dbContext.Categories.AddRange(Categories);
                }
            }
            return dbContext.SaveChanges() > 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Seeding Failed {ex}");
            return false;
        }
    }




    public static List<T> LoadDataFromJsonFile<T>(string fileName)
    {
        // D:\Route Solutions\MVC\Session02\GymManagementSystemSolution\GymManagementPL\wwwroot\Files\categories.json
        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files", fileName);

        if (!File.Exists(filePath))
            throw new FileNotFoundException();

        string Data = File.ReadAllText(filePath);
        var Options = new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true
        };

        return JsonSerializer.Deserialize<List<T>>(Data, Options) ?? new List<T>();


    }
}
