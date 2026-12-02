using System.Text.Json;
using Homepage.Models;

namespace Homepage.Services;

public class ProfileService
{
    public Profile Profile { get; }

    public ProfileService(IWebHostEnvironment env)
    {
        string path = Path.Combine(env.ContentRootPath, "Data", "profile.json");
        string json = File.ReadAllText(path);
        Profile = JsonSerializer.Deserialize<Profile>(
            json,
            new JsonSerializerOptions(JsonSerializerDefaults.Web)
        )!;
    }
}
