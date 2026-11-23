using System.ComponentModel.DataAnnotations;

namespace Web_Project.ViewModels;

public sealed class BloodRequestInput
{
    [Required]
    [RegularExpression("^(A\\+|A-|B\\+|B-|AB\\+|AB-|O\\+|O-)$", ErrorMessage = "Select a valid blood group.")]
    public string BloodGroup { get; set; } = "";

    [Range(1, 20, ErrorMessage = "Units must be between 1 and 20.")]
    public int Units { get; set; }

    [Required, StringLength(160)]
    public string Hospital { get; set; } = "";
}
