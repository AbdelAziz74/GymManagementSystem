namespace GymManagementDAL.Entities;

public class Session : BaseEntity
{
    public string Description { get; set; } = null!;
    public int Capacity { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public int CategoryId { get; set; }

    // Session - Category
    public Category SessionCategory { get; set; } = null!;
    public int TrainerId { get; set; }
    // Session - Trainer
    public Trainer SessionTrainer { get; set; } = null!;
    // Session - MemberSession

    public ICollection<MemberSession> SessionMembers { get; set; } = null!;

}
