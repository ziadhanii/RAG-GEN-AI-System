using System.ComponentModel.DataAnnotations;

namespace RagSystem.Models;

public class UploadFileVM
{
    [Display(Name = "File Name")]
    public string FileName { get; set; } = string.Empty;

    [Display(Name = "Select File")]
    public IFormFile? File { get; set; }
}
