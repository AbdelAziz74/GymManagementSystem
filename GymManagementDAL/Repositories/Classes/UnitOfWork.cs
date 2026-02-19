using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;

namespace GymManagementDAL.Repositories.Classes;

public class UnitOfWork : IUnitOfWork
{
    private readonly Dictionary<Type, object> _repositories = new();
    private readonly GymDbContext _dbContext;

    public UnitOfWork(GymDbContext dbContext, ISessionRepository sessionRepository, IMemberShipRepository memberShipRepository)
    {
        _dbContext = dbContext;
        SessionRepository = sessionRepository;
        MemberShipRepository = memberShipRepository;
    }

    public ISessionRepository SessionRepository { get; }

    public IMemberShipRepository MemberShipRepository { get; set; }

    public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
    {
        var EntityType = typeof(TEntity);
        if (_repositories.TryGetValue(EntityType, out var Repo))
            return (IGenericRepository<TEntity>)Repo;
        var NewRepo = new GenericRepository<TEntity>(_dbContext);
        _repositories[EntityType] = NewRepo;
        return NewRepo;
    }

    public int SaveChanges()
    {
        return _dbContext.SaveChanges();
    }
}
