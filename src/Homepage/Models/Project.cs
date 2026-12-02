namespace Homepage.Models;

/// <param name="Featured">Featured projects are shown as large cards, the rest as compact items.</param>
/// <param name="Category">Small label above the title, e.g. "Open Source · GitHub".</param>
/// <param name="Icon">Square icon next to the title.</param>
/// <param name="Logo">Wide logo that replaces icon and title (e.g. Papered).</param>
/// <param name="Highlight">Optional emphasized line below the description.</param>
public record Project(
    string Name,
    string Url,
    string Description,
    List<string> Tags,
    bool Featured = false,
    string? Category = null,
    string? Icon = null,
    string? Logo = null,
    string? Highlight = null
);
