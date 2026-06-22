using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using FormsAndValidation.Methods;

namespace FormsAndValidation.Models
{
    public class UserModel : IValidatableObject
    {
        [Required]
        [StringLength(50)]
        [Display(Name = "Ім'я")]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Прізвище")]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [FutureDate] 
        [Display(Name = "Бажана дата консультації")]
        public DateTime ConsultationDate { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "Будь ласка, оберіть тему консультації.")]
        [Display(Name = "Продукт для консультації")]
        public string SelectedProduct { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (SelectedProduct == "Основи" && ConsultationDate.DayOfWeek == DayOfWeek.Monday)
            {
                yield return new ValidationResult(
                    "Консультації щодо продукту «Основи» не проводяться по понеділках.",
                    new[] { nameof(ConsultationDate) } 
                );
            }
        }
    }
}
