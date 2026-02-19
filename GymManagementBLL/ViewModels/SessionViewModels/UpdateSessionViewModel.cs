using System.ComponentModel.DataAnnotations;

namespace GymManagementBLL.ViewModels.SessionViewModels;

public class UpdateSessionViewModel
{
    [Required(ErrorMessage = "Description Is Required")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Description Must be between 10 and 500")]
    public string Description { get; set; } = null!;

    [Required(ErrorMessage = "Start Date Is Required")]
    [Display(Name = "Start Date & Time")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "End Date Is Required")]
    [Display(Name = "End Date & Time")]
    public DateTime EndDate { get; set; }

    [Required(ErrorMessage = "Trainer Is Required")]
    [Display(Name = "Trainer")]
    public int TrainerId { get; set; }
}
