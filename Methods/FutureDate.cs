using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;


namespace FormsAndValidation.Methods
{
    public class FutureDate : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateTime date)
            {
                if (date.Date <= DateTime.Today)
                {
                    return new ValidationResult("Дата консультації має бути у майбутньому.");
                }

                if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                {
                    return new ValidationResult("Консультації у вихідні дні (субота та неділя) не проводяться.");
                }

                return ValidationResult.Success;
            }

            return new ValidationResult("Введено некоректну дату.");
        }
        public void AddValidation(ClientModelValidationContext context)
        {
            if (!context.Attributes.ContainsKey("data-val"))
            {
                context.Attributes.Add("data-val", "true");
            }
            context.Attributes.Add("data-val-futurebusinessdate", "Дата має бути у майбутньому і не припадати на вихідний день.");
        }
    }
}
