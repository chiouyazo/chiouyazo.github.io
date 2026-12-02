namespace Homepage.Models;

public record Profile(
    string Name,
    string ImageUrl,
    int BirthYear,
    int BirthMonth,
    string Location,
    string Role,
    string Bio,
    List<ProfileLink> Links,
    List<List<string>> Stack,
    List<Project> Projects,
    List<Job> Experience
)
{
    public int Age
    {
        get
        {
            DateTime now = DateTime.Now;
            int age = now.Year - BirthYear;
            if (now.Month < BirthMonth)
                age--;
            return age;
        }
    }
}
