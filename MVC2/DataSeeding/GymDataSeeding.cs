using MVC2.Contexts;
using MVC2.Entities;
using System.Text.Json;

namespace MVC2.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext, string folderPath, CancellationToken ct = default)
        {
            try
            {
                if (!dbContext.Plans.Any())
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", folderPath);
                    dbContext.Plans.AddRange(plans);
                    await dbContext.SaveChangesAsync(ct);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private static IEnumerable<T> LoadDataFromJsonFile<T>(string fileName, string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Seed data not found");
            };

            var jsonData = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData,options) ?? [];
        }
    }
}
