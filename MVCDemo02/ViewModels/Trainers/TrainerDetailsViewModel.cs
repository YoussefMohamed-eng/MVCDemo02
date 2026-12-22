namespace MVCDemo03.ViewModels.Trainers
{
    public class TrainerDetailsViewModel : TrainerViewModel
    {
        public string Gender { get; set; } = default!;
        public string DateOfBirth { get; set; } = default!;
        public string HireDate { get; set; } = default!;
    }
}
