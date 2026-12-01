using System.Numerics;

namespace G-NET-88-MCV03.Repositories.Classes.Interfaces
{
    public interface IPlanService
{
    Task<IEnumerable<PlanVie Model>> GetAllPlansAsync(CancellationToken ct = default);


    Task<UpdatePlanViewModel?> GetPlanViewModelAsync(int planId, CancellationToken ct = default);


    Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default);

    Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default);
}
}
