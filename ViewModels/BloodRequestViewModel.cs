namespace Web_Project.ViewModels;

public sealed record BloodRequestViewModel(
    int Id,
    string BloodGroup,
    int Units,
    string Hospital,
    string Status,
    DateTime CreatedAtUtc);
