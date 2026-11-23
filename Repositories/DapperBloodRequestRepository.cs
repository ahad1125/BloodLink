using Dapper;
using Web_Project.Data;
using Web_Project.Models;
using Web_Project.ViewModels;

namespace Web_Project.Repositories;

public sealed class DapperBloodRequestRepository(IDbConnectionFactory connectionFactory) : IBloodRequestRepository
{
    public async Task<IReadOnlyList<BloodRequest>> GetForRequesterAsync(
        string requesterId,
        CancellationToken cancellationToken = default)
    {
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

        return request;
    }
}
