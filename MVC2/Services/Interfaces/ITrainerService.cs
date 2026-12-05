using MVC2.Entities;
using MVC2.ViewModels.TrainerViews;

namespace MVC2.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<TrainerDetailsViewModel?> GetTrainerAsync(int id, CancellationToken ct = default);
        Task<bool> CreateTrainerAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default);
        Task<bool> UpdateTrainerAsync(int id,UpdateTrainerViewModel updateTrainer, CancellationToken ct = default);
        Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default);
        Task<UpdateTrainerViewModel?> GetTrainersToUpdateAsync(int id, CancellationToken ct = default);

    }
}
