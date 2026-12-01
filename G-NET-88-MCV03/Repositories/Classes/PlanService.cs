using GymManagementSystemG02.Repositories.Interfaces;

namespace G-NET-88-MCV03.Repositories.Classes
{
    public class PlanService: IPlanService
{
    private readonly IPlanRepository _planRepository;
    private readonly IMembershipRepository _membershipRepository;

    public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository)
    {
        _planRepository = planRepository;
        _membershipRepository = membershipRepository;
    }

    public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
    {
        var plans = await _planRepository.GetAllAsync();

        var planviewModel = plans.Select(p => new PlanViewModel()
        {
            Id = p.Id,
            Description = p.Description,
            DurationDays = p.DurationDays,
            IsActive = p.IsActive,
            Name = p.name,
            Price = p.Price
        });
    }

    public Task<UpdatePlanViewModel?> GetPlanViewModelAsync(int planId, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetPlanById(planId, ct);

        if (plan is null || !plan.IsActive) return null;

        if (await _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct))
            return null;

        return new UpdatePlanViewModel()
        {
            PlanName = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price
        };
    }

    public Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetPlanById(id, ct);
        if (plan is null || !plan.IsActive) return false;

        if (await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct))
            return false;

        plan.DurationDays = model.DurationDays;
        plan.Description = model.Description;
        plan.Price = model.Price;
        plan.UpdatedAt = DateTime.Now;

        return await _planRepository.UpdateAsync(ct) > 0;
    }

    public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetPlanById(planId, ct);

        if (plan is null || (await _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct)))
            return false;

        plan.IsActive = !plan.IsActive;
        plan.UpdatedAt = DateTime.Now;

        return await _planRepository.UpdateAsync(ct) > 0;
    }

}
}
