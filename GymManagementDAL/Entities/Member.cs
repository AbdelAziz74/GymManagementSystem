namespace GymManagementDAL.Entities;

public class Member : GymUser
{
    // JoinDate == CreatedAt Of BaseEntity
    public string Photo { get; set; } = null!;

    // Member - HealthRecord
    public HealthRecord HealthRecord { get; set; } = null!;

    // Member - MemberShips
    public ICollection<MemberShip> MemberShips { get; set; } = null!;
    // Member - MemberSessions
    public ICollection<MemberSession> MemberSessions { get; set; } = null!;


}
