namespace BiblioApp.Models;

public class AdminDashboardViewModel
{
    public int TotalBooks { get; set; }
    public int TotalMembers { get; set; }
    public int AvailableCopies { get; set; }
    public int TotalCopies { get; set; }
    public IReadOnlyList<AdminDashboardBookViewModel> LatestBooks { get; set; } = Array.Empty<AdminDashboardBookViewModel>();
    public IReadOnlyList<AdminDashboardMemberViewModel> Members { get; set; } = Array.Empty<AdminDashboardMemberViewModel>();
}

public class AdminDashboardBookViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
}

public class AdminDashboardMemberViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public string Initials
    {
        get
        {
            var parts = Name.Split(new[] { '@', '.', ' ', '-', '_' }, StringSplitOptions.RemoveEmptyEntries);
            var initials = string.Concat(parts.Take(2).Select(part => char.ToUpperInvariant(part[0])));
            return string.IsNullOrEmpty(initials) ? "M" : initials;
        }
    }
}
