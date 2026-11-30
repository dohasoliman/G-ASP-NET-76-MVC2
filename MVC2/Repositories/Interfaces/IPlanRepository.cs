using MVC2.Entities;

namespace MVC2.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken ct = default);
        Task<Plan?> GetPlanByIdAsync(int id,CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);

    }
}
