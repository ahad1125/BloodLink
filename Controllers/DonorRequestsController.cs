using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Web_Project.Models;
using Web_Project.Repositories;
using Web_Project.Services;
using Web_Project.ViewModels;

namespace Web_Project.Controllers;

[ApiController]
[Authorize(Roles = "Donor")]
[Route("api/donor/requests")]
public sealed class DonorRequestsController(
    UserManager<ApplicationUser> userManager,
    IBloodRequestRepository bloodRequestRepository,
    IHubContext<NotificationsHub> notifications) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BloodRequestViewModel>>> GetMatching(CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();

        var compatibleGroups = BloodCompatibility.GetRecipientGroups(user.BloodGroup);
        if (compatibleGroups.Count == 0)
            return Ok(Array.Empty<BloodRequestViewModel>());

        var requests = await bloodRequestRepository.GetMatchingForDonorAsync(compatibleGroups, cancellationToken);
        return Ok(requests.Select(ToViewModel).ToArray());
    }

    [HttpPost("{requestId:int}/accept")]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult<BloodRequestViewModel>> Accept(int requestId, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();

        var compatibleGroups = BloodCompatibility.GetRecipientGroups(user.BloodGroup);
        if (compatibleGroups.Count == 0) return BadRequest(new { message = "Add a valid blood group to your donor profile first." });

        var request = await bloodRequestRepository.AcceptForDonorAsync(
            requestId,
            user.Id,
            compatibleGroups,
            cancellationToken);

        if (request is null)
            return Conflict(new { message = "This request is no longer available for your blood group." });

        await notifications.Clients.Group(NotificationsHub.UserGroup(request.RequesterId))
            .SendAsync("DonorAcceptedRequest", new
            {
                message = $"A donor has responded to your {request.BloodGroup} request at {request.Hospital}.",
                requestId = request.Id
            }, cancellationToken);

        return Ok(ToViewModel(request));
    }

    private static BloodRequestViewModel ToViewModel(BloodRequest request) => new(
        request.Id,
        request.BloodGroup,
        request.Units,
        request.Hospital,
        request.Status,
        request.CreatedAtUtc);
}
