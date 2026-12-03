using Dapper;
using Microsoft.Extensions.Caching.Memory;
using Web_Project.Data;
using Web_Project.Models;
using Web_Project.ViewModels;

namespace Web_Project.Repositories;

public sealed class DapperBloodRequestRepository(
    IDbConnectionFactory connectionFactory,
    IMemoryCache cache) : IBloodRequestRepository
{
    private static string CacheKey(string requesterId) => $"blood-requests:requester:{requesterId}";

    public async Task<IReadOnlyList<BloodRequest>> GetForRequesterAsync(
        string requesterId,
        CancellationToken cancellationToken = default)
    {
        var cachedRequests = await cache.GetOrCreateAsync<IReadOnlyList<BloodRequest>>(CacheKey(requesterId), async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
        const string sql = """
            SELECT Id, BloodGroup, Units, Hospital, RequesterId, CreatedAtUtc, Status
            FROM BloodRequests
            WHERE RequesterId = @RequesterId
            ORDER BY CreatedAtUtc DESC
            LIMIT 10;
            """;

        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        var requests = await connection.QueryAsync<BloodRequest>(
            new CommandDefinition(sql, new { RequesterId = requesterId }, cancellationToken: cancellationToken));
        return requests.AsList();
        });
        return cachedRequests ?? Array.Empty<BloodRequest>();
    }

    public async Task<IReadOnlyList<BloodRequest>> GetMatchingForDonorAsync(
        IReadOnlyList<string> compatibleBloodGroups,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, BloodGroup, Units, Hospital, RequesterId, CreatedAtUtc, Status, DonorId
            FROM BloodRequests
            WHERE Status = 'Matching' AND BloodGroup IN @BloodGroups
            ORDER BY CreatedAtUtc DESC
            LIMIT 50;
            """;

        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        var requests = await connection.QueryAsync<BloodRequest>(
            new CommandDefinition(sql, new { BloodGroups = compatibleBloodGroups }, cancellationToken: cancellationToken));
        return requests.AsList();
    }

    public async Task<BloodRequest?> AcceptForDonorAsync(
        int requestId,
        string donorId,
        IReadOnlyList<string> compatibleBloodGroups,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE BloodRequests
            SET Status = 'Donor accepted', DonorId = @DonorId
            WHERE Id = @Id AND Status = 'Matching' AND BloodGroup IN @BloodGroups
            RETURNING Id, BloodGroup, Units, Hospital, RequesterId, CreatedAtUtc, Status, DonorId;
            """;

        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        var request = await connection.QuerySingleOrDefaultAsync<BloodRequest>(
            new CommandDefinition(sql, new { Id = requestId, DonorId = donorId, BloodGroups = compatibleBloodGroups }, cancellationToken: cancellationToken));

        if (request is not null)
            cache.Remove(CacheKey(request.RequesterId));

        return request;
    }

    public async Task<BloodRequest> CreateAsync(
        string requesterId,
        BloodRequestInput input,
        CancellationToken cancellationToken = default)
    {
        var request = new BloodRequest
        {
            BloodGroup = input.BloodGroup,
            Units = input.Units,
            Hospital = input.Hospital.Trim(),
            RequesterId = requesterId,
            CreatedAtUtc = DateTime.UtcNow,
            Status = "Matching"
        };

        const string insertSql = """
            INSERT INTO BloodRequests (BloodGroup, Units, Hospital, RequesterId, CreatedAtUtc, Status)
            VALUES (@BloodGroup, @Units, @Hospital, @RequesterId, @CreatedAtUtc, @Status);
            SELECT last_insert_rowid();
            """;

        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        request.Id = await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(insertSql, request, cancellationToken: cancellationToken));

        cache.Remove(CacheKey(requesterId));
        return request;
    }
}
