using GymManagementDAL.Entities.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace GymManagementBLL.ViewModels.MemberViewModels;

public class CreateMemberViewModel
{
    [Required(ErrorMessage = "Photo Is Required")]
    [Display(Name = "Profile Photo")]
    public IFormFile PhotoFile { get; set; } = null!;

    [Required(ErrorMessage = "Name Is Required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name Must Be Between 2 And 50 Char")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name Can Contain Only Letters And Spaces")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Email Is Required")]
    [EmailAddress(ErrorMessage = "Invalid Email Format")]
    [DataType(DataType.EmailAddress)] // UI Hint
    [StringLength(100, MinimumLength = 5, ErrorMessage = "Email Must be Between 5 and 100 char")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Phone Is Required")]
    [Phone(ErrorMessage = "Invalid Phone Format")]
    [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone Number Must be Vaild Egyptian Phone Number")]
    [DataType(DataType.PhoneNumber)]
    public string Phone { get; set; } = null!;

    [Required(ErrorMessage = "Date Of Birth Is Required")]
    [DataType(DataType.Date)]
    public DateOnly DataOfBirth { get; set; }

    [Required(ErrorMessage = "Gender Is Required")]
    public Gender Gender { get; set; }

    [Required(ErrorMessage = "Building Number Is Required")]
    [Range(1, 9000, ErrorMessage = "Building Number Must be Between 1 and 9000")]
    public int BuildingNumber { get; set; }

    [Required(ErrorMessage = "Street Is Required")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "Street Must Be Between 2 And 30 Char")]
    public string Street { get; set; } = null!;

    [Required(ErrorMessage = "City Is Required")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "City Must Be Between 2 And 30 Char")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City Can Contain Only Letters And Spaces")]
    public string City { get; set; } = null!;
    [Required(ErrorMessage = "Health Record Is Required")]
    public HealthRecordViewModel HealthRecordViewModel { get; set; } = null!;


}
