using GymManagementDAL.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagementBLL.ViewModels.TrainerViewModel;

public class CreateTrainerViewModel
{
    [Required(ErrorMessage = "Name is required")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]

    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Phone number is required")]
    [Phone(ErrorMessage = "Invalid phone number")]
    [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone Number Must be Vaild Egyptian Phone Number")]

    public string Phone { get; set; } = null!;

    [Required(ErrorMessage = "Date Of Birth Is Required")]
    [DataType(DataType.Date)]
    public DateOnly DateOfBirth { get; set; }

    [Required(ErrorMessage = "Gender Is Required")]
    public Gender Gender { get; set; }

    [Required(ErrorMessage = "Building Number Is Required")]
    [Range(1, int.MaxValue, ErrorMessage = "Building Number Must be greater than 0")]
    public int BuildingNumber { get; set; }

    [Required(ErrorMessage = "Street Is Required")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "Street Must Be Between 2 And 30 Char")]
    public string Street { get; set; } = null!;

    [Required(ErrorMessage = "City Is Required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "City Must Be Between 2 And 100 Char")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City Can Contain Only Letters And Spaces")]
    public string City { get; set; } = null!;

    [Required(ErrorMessage = "Specialty Is Required")]
    [EnumDataType(typeof(Specialties))]

    public Specialties Specialties { get; set; }
}
