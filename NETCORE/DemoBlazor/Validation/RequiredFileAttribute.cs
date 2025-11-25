using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;
namespace DemoBlazor.Validation;

public class RequiredFileAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {

        // Check if the value (file input) itself is null
        if (value is IBrowserFile file && file != null)
            return ValidationResult.Success;

        // Try to inspect the model dynamically
        var modelType = validationContext.ObjectInstance.GetType();
        var fileProp = modelType.GetProperty("File");
        var existingFileProp = modelType.GetProperty("ExistingFileName");

        var fileValue = fileProp?.GetValue(validationContext.ObjectInstance);
        var existingFileValue = existingFileProp?.GetValue(validationContext.ObjectInstance);

        // Validation rule: Either a file must be uploaded OR an existing file must be present
        if (fileValue == null && string.IsNullOrEmpty(existingFileValue?.ToString()))
        {
            return new ValidationResult(ErrorMessage ?? "A file must be uploaded or selected.");
        }

        return ValidationResult.Success;
    }
}
