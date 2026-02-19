using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.TrainerViewModel;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;

namespace GymManagementBLL.Services.Classes;

public class TrainerService : ITrainerService
{
    private readonly IUnitOfWork _unitOfWork;

    public TrainerService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public bool CreateTrainer(CreateTrainerViewModel CreatedTrainer)
    {
        try
        {
            var Repo = _unitOfWork.GetRepository<Trainer>();
            if (IsEmailExists(CreatedTrainer.Email) || IsPhoneExists(CreatedTrainer.Phone))
                return false;

            var Trainer = new Trainer()
            {
                Name = CreatedTrainer.Name,
                Email = CreatedTrainer.Email,
                Phone = CreatedTrainer.Phone,
                DateOfBirth = CreatedTrainer.DateOfBirth,
                Specialties = CreatedTrainer.Specialties,
                Gender = CreatedTrainer.Gender,
                Address = new Address()
                {
                    BuildingNumber = CreatedTrainer.BuildingNumber,
                    City = CreatedTrainer.City,
                    Street = CreatedTrainer.Street
                }
            };
            Repo.Add(Trainer);
            return _unitOfWork.SaveChanges() > 0;

        }
        catch (Exception) { return false; }
    }

    public IEnumerable<TrainerViewModel> GetAllTrainers()
    {
        var trainers = _unitOfWork.GetRepository<Trainer>().GetAll();
        if (trainers == null || !trainers.Any())
            return [];

        return trainers.Select(X => new TrainerViewModel
        {
            Id = X.Id,
            Name = X.Name,
            Email = X.Email,
            Phone = X.Phone,
            DateOfBirth = X.DateOfBirth,

        });
    }

    public TrainerViewModel? GetTrainerDetails(int trainerId)
    {
        var Trainer = _unitOfWork.GetRepository<Trainer>().GetById(trainerId);
        if (Trainer is null)
            return null;

        return new TrainerViewModel
        {
            Email = Trainer.Email,
            Name = Trainer.Name,
            Phone = Trainer.Phone,
            Address = $"{Trainer.Address.BuildingNumber} _ {Trainer.Address.City} _ {Trainer.Address.Street}",
        };

    }

    public TrainerToUpdateViewModel? GetTrainerToUpdate(int trainerId)
    {
        var Trainer = _unitOfWork.GetRepository<Trainer>().GetById(trainerId);
        if (Trainer is null)
            return null;

        return new TrainerToUpdateViewModel()
        {
            Name = Trainer.Name,
            Email = Trainer.Email,
            Phone = Trainer.Phone,
            Street = Trainer.Address.Street,
            BuildingNumber = Trainer.Address.BuildingNumber,
            City = Trainer.Address.City,
            Specialties = Trainer.Specialties,
        };
    }

    public bool RemoveTrainer(int trainerId)
    {
        var Repo = _unitOfWork.GetRepository<Trainer>();
        var TrainerToRemove = Repo.GetById(trainerId);
        if (TrainerToRemove is null || HasActiveSession(trainerId))
            return false;

        Repo.Delete(TrainerToRemove);
        return _unitOfWork.SaveChanges() > 0;
    }
    public bool UpdateTrainerDetails(TrainerToUpdateViewModel updatedTrainer, int trainerId)
    {
        var Repo = _unitOfWork.GetRepository<Trainer>();
        var TrainerToUpdate = Repo.GetById(trainerId);

        if (TrainerToUpdate is null || IsEmailExists(updatedTrainer.Email) || IsPhoneExists(updatedTrainer.Phone))
            return false;

        TrainerToUpdate.Email = updatedTrainer.Email;
        TrainerToUpdate.Phone = updatedTrainer.Phone;
        TrainerToUpdate.Address.BuildingNumber = updatedTrainer.BuildingNumber;
        TrainerToUpdate.Address.City = updatedTrainer.City;
        TrainerToUpdate.Address.Street = updatedTrainer.Street;
        TrainerToUpdate.Specialties = updatedTrainer.Specialties;
        TrainerToUpdate.UpdatedAt = DateTime.Now;
        Repo.Update(TrainerToUpdate);
        return _unitOfWork.SaveChanges() > 0;
    }


    #region HelperMethods

    private bool IsEmailExists(string email)
    {
        return _unitOfWork.GetRepository<Trainer>().GetAll(X => X.Email == email).Any();
    }
    private bool IsPhoneExists(string phone)
    {
        return _unitOfWork.GetRepository<Trainer>().GetAll(X => X.Phone == phone).Any();
    }

    private bool HasActiveSession(int Id)
    {
        return _unitOfWork.GetRepository<Session>().GetAll(X => X.TrainerId == Id && X.StartDate > DateTime.Now).Any();

    }


    #endregion
}
