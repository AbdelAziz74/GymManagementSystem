using GymManagementBLL.ViewModels.TrainerViewModel;

namespace GymManagementBLL.Services.Interfaces;

public interface ITrainerService
{
    IEnumerable<TrainerViewModel> GetAllTrainers();
    bool CreateTrainer(CreateTrainerViewModel CreatedTrainer);
    TrainerViewModel? GetTrainerDetails(int trainerId);
    TrainerToUpdateViewModel? GetTrainerToUpdate(int trainerId);
    bool UpdateTrainerDetails(TrainerToUpdateViewModel updatedTrainer, int trainerId);
    bool RemoveTrainer(int trainerId);
}
