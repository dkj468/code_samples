using System.ComponentModel.DataAnnotations;

namespace DemoBlazor.Models;

public class AddCifFile
{
    [Required]
    public string FileName { get; set; }
    public string Description { get; set; }
    public string Keywords { get; set; }
    public string FilePath { get; set; }
}
