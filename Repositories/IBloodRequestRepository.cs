using Web_Project.Models;
using Web_Project.ViewModels;

namespace Web_Project.Repositories;

public interface IBloodRequestRepository
{
    Task<IReadOnlyList<BloodRequest>> GetForRequesterAsync(string requesterId, CancellationToken cancellationToken = default);

    Task<BloodRequest> CreateAsync(
        string requesterId,
        BloodRequestInput input,
        CancellationToken cancellationToken = default);
}
