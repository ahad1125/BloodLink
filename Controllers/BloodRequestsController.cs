using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Microsoft.AspNetCore.SignalR;
using Web_Project.Models;
using Web_Project.Repositories;
using Web_Project.Services;
using Web_Project.ViewModels;

namespace Web_Project.Controllers;

[ApiController]
[Authorize(Roles = "Requester")]
[Route("api/blood-requests")]
public sealed class BloodRequestsController(
    UserManager<ApplicationUser> userManager,
    IBloodRequestRepository bloodRequestRepository,
    IHubContext<NotificationsHub> notifications) : ControllerBase
{
    private const string DraftSessionKey = "blood-request-draft";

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
        HttpContext.Session.Remove(DraftSessionKey);
        await notifications.Clients.Group(NotificationsHub.DonorsForRecipientGroup(request.BloodGroup))
            .SendAsync("BloodRequestCreated", new
            {
                message = $"A {request.BloodGroup} blood request was posted for {request.Hospital}.",
                requestId = request.Id,
                createdAtUtc = request.CreatedAtUtc
            }, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ToViewModel(request));
    }

    [HttpGet("draft")]
    public ActionResult<BloodRequestDraft> GetDraft()
    {
        var json = HttpContext.Session.GetString(DraftSessionKey);
        return json is null ? NoContent() : Ok(JsonSerializer.Deserialize<BloodRequestDraft>(json));
    }

    [HttpPost("draft")]
    [ValidateAntiForgeryToken]
    public IActionResult SaveDraft([FromForm] BloodRequestDraft draft)
    {
        HttpContext.Session.SetString(DraftSessionKey, JsonSerializer.Serialize(draft));
        return NoContent();
    }

    [HttpDelete("draft")]
    [ValidateAntiForgeryToken]
    public IActionResult ClearDraft()
    {
        HttpContext.Session.Remove(DraftSessionKey);
        return NoContent();
    }

    private static BloodRequestViewModel ToViewModel(BloodRequest request) => new(
        request.Id,
        request.BloodGroup,
        request.Units,
        request.Hospital,
        request.Status,
        request.CreatedAtUtc);
}

public sealed class BloodRequestDraft
{
    public string? BloodGroup { get; set; }
    public int? Units { get; set; }
    public string? Hospital { get; set; }
}
