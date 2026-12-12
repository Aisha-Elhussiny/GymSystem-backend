using GymSystem_backend.Entities.Enum;
using System.ComponentModel.DataAnnotations;

namespace GymSystem_backend.ViewModels.Trainer;

public class TrainerToUpdateViewModel
{
    [Required, StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = "";

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.PhoneNumber)]
    [RegularExpression(@"^01[0125][0-9]{8}$", ErrorMessage = "Enter a valid Egyptian mobile number.")]
    public string Phone { get; set; } = "";

    [Required, EnumDataType(typeof(Specialities)), Display(Name = "Specialty")]
    public Specialities? Specialties { get; set; }

    [Range(1, 9000), Display(Name = "Building No.")]
    public int BuildingNumber { get; set; }

    [Required, StringLength(150, MinimumLength = 2)]
    public string Street { get; set; } = "";

    [Required, StringLength(100, MinimumLength = 2)]
    public string Country { get; set; } = "";
}
