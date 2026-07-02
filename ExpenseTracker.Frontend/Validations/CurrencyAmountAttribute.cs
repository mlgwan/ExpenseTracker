using System.ComponentModel.DataAnnotations;

public class CurrencyAmountAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        
        if (value is not decimal amount)
        {
            return new ValidationResult("Invalid currency value.");
        }
        if (amount <= 0)
            return new ValidationResult("Amount must be greater than 0.");

        if (decimal.Round(amount, 2) != amount)
            return new ValidationResult("Amount must be rounded to two decimal places.");
        

        return ValidationResult.Success;
    }
}