using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Web_Project.Models;

public class ApplicationUser : IdentityUser
{
    [PersonalData]
    public string FullName { get; set; } = "";

    [PersonalData]
    public string City { get; set; } = "";

    [PersonalData]
    public string AccountType { get; set; } = "Requester";

    [PersonalData]
    public string? BloodGroup { get; set; }
}

public class BloodRequest
{
    public int Id { get; set; }
    public string BloodGroup { get; set; } = "";
    public int Units { get; set; }
    public string Hospital { get; set; } = "";
    public string RequesterId { get; set; } = "";
    public ApplicationUser? Requester { get; set; }
    public string? DonorId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Matching";
}
