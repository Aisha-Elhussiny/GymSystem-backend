using GymSystem_backend.Entities.Enum;
using System.ComponentModel.DataAnnotations;

namespace GymSystem_backend.ViewModels.Trainer;

public class CreateTrainerViewModel : TrainerToUpdateViewModel
{
    [Required, DataType(DataType.Date), Display(Name = "Date of birth")]
    public DateOnly? DateOfBirth { get; set; }

    [Required, EnumDataType(typeof(Gender))]
    public Gender? Gender { get; set; }
}
