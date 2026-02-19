using System.ComponentModel.DataAnnotations;

namespace GymManagementBLL.ViewModels.PlanViewModels;

public class UpdatePlanViewModel
{
    public string PlanName { get; set; } = null!;

    [Required(ErrorMessage = "Description Is Required")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "Description Must be Between 5 and 200 char")]
    public string Description { get; set; } = null!;

    [Range(1, 365, ErrorMessage = "Duration Days Must be Between 1 and 365")]
    [Required(ErrorMessage = "Duration Days Is Required")]
    public int DurationDays { get; set; }

    [Required(ErrorMessage = "Price Is Required")]
    [Range(0.1, 10000, ErrorMessage = "Price Must be Between 0.1 and 10000")]
    public decimal Price { get; set; }
}
