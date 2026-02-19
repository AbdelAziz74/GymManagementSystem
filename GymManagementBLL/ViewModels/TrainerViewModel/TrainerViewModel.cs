using GymManagementDAL.Entities.Enums;

namespace GymManagementBLL.ViewModels.TrainerViewModel;

public class TrainerViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public string Phone { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Address { get; set; } = null!;
    public Specialties Specialties { get; set; }

}
