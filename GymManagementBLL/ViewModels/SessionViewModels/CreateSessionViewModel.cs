using System.ComponentModel.DataAnnotations;

namespace GymManagementBLL.ViewModels.SessionViewModels;

public class CreateSessionViewModel
{
    [Required(ErrorMessage = "Description Is Required")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Description Must be between 10 and 500")]
    public string Description { get; set; } = null!;

    [Required(ErrorMessage = "Capacity Is Required")]
    [Range(0, 25, ErrorMessage = "Capacity Must be between 0 and 25")]
    public string Capacity { get; set; } = null!;

    [Required(ErrorMessage = "Start Date Is Required")]
    [Display(Name = "Start Date & Time")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "End Date Is Required")]
    [Display(Name = "End Date & Time")]
    public DateTime EndDate { get; set; }

    [Required(ErrorMessage = "Trainer Is Required")]
    [Display(Name = "Trainer")]
    public int TrainerId { get; set; }

    [Required(ErrorMessage = "Category Is Required")]
    [Display(Name = "Category")]

    public int CategoryId { get; set; }
}
