namespace Web_Project.Services;

public static class BloodCompatibility
{
    private static readonly IReadOnlyDictionary<string, string[]> RecipientGroupsByDonor =
        new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["O-"] = ["O-", "O+", "A-", "A+", "B-", "B+", "AB-", "AB+"],
            ["O+"] = ["O+", "A+", "B+", "AB+"],
            ["A-"] = ["A-", "A+", "AB-", "AB+"],
            ["A+"] = ["A+", "AB+"],
            ["B-"] = ["B-", "B+", "AB-", "AB+"],
            ["B+"] = ["B+", "AB+"],
            ["AB-"] = ["AB-", "AB+"],
            ["AB+"] = ["AB+"]
        };

    public static IReadOnlyList<string> GetRecipientGroups(string? donorBloodGroup) =>
        donorBloodGroup is not null && RecipientGroupsByDonor.TryGetValue(donorBloodGroup, out var groups)
            ? groups
            : Array.Empty<string>();
}
