using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Web_Project.Models;

namespace Web_Project.Services;

[Authorize]
public sealed class NotificationsHub(UserManager<ApplicationUser> userManager) : Hub
{
    public static string DonorsForRecipientGroup(string recipientBloodGroup) => $"bloodlink:donors-for:{recipientBloodGroup}";
    public static string UserGroup(string userId) => $"bloodlink:user:{userId}";

    public override async Task OnConnectedAsync()
    {
        var principal = Context.User;
        if (principal?.Identity?.IsAuthenticated != true)
        {
            await base.OnConnectedAsync();
            return;
        }

        var user = await userManager.GetUserAsync(principal);
        if (user is not null)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, UserGroup(user.Id));

            if (Context.User?.IsInRole("Donor") == true)
            {
                foreach (var recipientGroup in BloodCompatibility.GetRecipientGroups(user.BloodGroup))
                    await Groups.AddToGroupAsync(Context.ConnectionId, DonorsForRecipientGroup(recipientGroup));
            }
        }

        await base.OnConnectedAsync();
    }
}
