using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Web_Project.Models;
using Web_Project.Repositories;
using Web_Project.ViewModels;

namespace Web_Project.Controllers;

[ApiController]
[Authorize(Roles = "Requester")]
[Route("api/blood-requests")]
public sealed class BloodRequestsController(
    UserManager<ApplicationUser> userManager,
    IBloodRequestRepository bloodRequestRepository) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<BloodRequestViewModel>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BloodRequestViewModel>>> GetMine(CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();

        var requests = await bloodRequestRepository.GetForRequesterAsync(user.Id, cancellationToken);
        return Ok(requests.Select(ToViewModel).ToArray());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ProducesResponseType(typeof(BloodRequestViewModel), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BloodRequestViewModel>> Create(
        [FromForm] BloodRequestInput input,
        CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();

        var request = await bloodRequestRepository.CreateAsync(user.Id, input, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ToViewModel(request));
    }

    private static BloodRequestViewModel ToViewModel(BloodRequest request) => new(
        request.Id,
        request.BloodGroup,
        request.Units,
        request.Hospital,
        request.Status,
        request.CreatedAtUtc);
}
