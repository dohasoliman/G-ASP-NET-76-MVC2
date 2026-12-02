using MVC2.ViewModels.PlanViews;

namespace MVC2.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<EditPlanViewModel?> GetPlanByToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatPlanAsync(int id, EditPlanViewModel viewModel, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}
