using System.ComponentModel.DataAnnotations;

namespace DemoBlazor.Models;

public class CifFile
{
    public int Id { get; set; }
    [Required]
    public string FileName { get; set; }
    public string Description { get; set; }
    public DateTime UploadDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    public string Keywords { get; set; }
    public string FilePath { get; set; }

}
