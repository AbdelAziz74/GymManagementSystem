using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace GymManagementDAL.Repositories.Classes
{
    public class MemberShipRepository : GenericRepository<MemberShip>, IMemberShipRepository
    {
        private readonly GymDbContext _GymDbContext;

        public MemberShipRepository(GymDbContext GymDbContext) : base(GymDbContext)
        {
            _GymDbContext = GymDbContext;
        }

        public MemberShip? GetFirstorDefault(Func<MemberShip, bool>? filter = null)
        {
            var memberShip = _GymDbContext.MemberShips.FirstOrDefault(filter ?? (_ => true));
            return memberShip;
        }

        IEnumerable<MemberShip> IMemberShipRepository.GetAllMemberShipsWithMembersAndPlans(Func<MemberShip, bool>? filter)
        {
            var MemberShips = _GymDbContext.MemberShips
                                           .Include(ms => ms.Member)
                                           .Include(ms => ms.Plan)
                                           .Where(filter ?? (_ => true));
            return MemberShips;
        }
    }
}