using System.ComponentModel.DataAnnotations;

namespace Tutorial10.ViewModels;

public class AddNoteViewModel
{
    [Required]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Content { get; set; } = string.Empty;
}
