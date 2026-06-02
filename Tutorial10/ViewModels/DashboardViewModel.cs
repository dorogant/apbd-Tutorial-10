using Tutorial10.Models;

namespace Tutorial10.ViewModels;

public class DashboardViewModel
{
    public AddNoteViewModel Note { get; set; } = new();

    public IReadOnlyList<UserNote> Notes { get; set; } = [];
}
