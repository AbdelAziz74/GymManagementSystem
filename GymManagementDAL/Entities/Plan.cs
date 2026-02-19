namespace GymManagementDAL.Entities;

public class Plan : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int DurationDays { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
    // Plan - MemberShips
    public ICollection<MemberShip> PlanMembers { get; set; } = null!;
}
