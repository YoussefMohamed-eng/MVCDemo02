using System.ComponentModel.DataAnnotations;

namespace MVCDemo03.ViewModels.Sessions
{
    public class CreateSessionViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 500 characters")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Trainer is required")]
        [Display(Name = "Trainer")]
        public int? TrainerId { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [Display(Name = "Start Date & Time")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [Display(Name = "End Date & Time")]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Capacity is required")]
        [Range(1, 25, ErrorMessage = "Capacity must be between 1 and 25")]
        public int Capacity { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartDate <= DateTime.Now)
                yield return new ValidationResult("Start date must be in the future", new[] { nameof(StartDate) });
            if (EndDate <= StartDate)
                yield return new ValidationResult("End date must be after the start date", new[] { nameof(EndDate) });
        }
    }
}
