using Dapper;
using DGOL.API.Data;
using DGOL.API.Models;

namespace DGOL.API.Repositories;

public class ConversationRepository : IConversationRepository
{
    private readonly IDbConnectionFactory _db;

    public ConversationRepository(IDbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<Conversation?> GetByIdAsync(int id)
    {
        using var conn = _db.CreateConnection();
        var conversationDict = new Dictionary<int, Conversation>();

        await conn.QueryAsync<Conversation, Message, Conversation>(
            """
            SELECT c.*, m.*
            FROM Conversations c
            LEFT JOIN Messages m ON m.ConversationId = c.Id
            WHERE c.Id = @Id
            ORDER BY m.CreatedAt
            """,
            (conv, msg) =>
            {
                if (!conversationDict.TryGetValue(conv.Id, out var existing))
                {
                    existing = conv;
                    conversationDict[conv.Id] = existing;
                }
                if (msg is not null) existing.Messages.Add(msg);
                return existing;
            },
            new { Id = id },
            splitOn: "Id");

        return conversationDict.Values.FirstOrDefault();
    }

    public async Task<(List<Conversation> Items, int Total)> GetByUserIdAsync(
        int userId, int page, int pageSize)
    {
        using var conn = _db.CreateConnection();
        var offset = (page - 1) * pageSize;

        var total = await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM Conversations WHERE UserId = @UserId",
            new { UserId = userId });

        var items = (await conn.QueryAsync<Conversation>(
            """
            SELECT * FROM Conversations
            WHERE UserId = @UserId
            ORDER BY UpdatedAt DESC, CreatedAt DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
            """,
            new { UserId = userId, Offset = offset, PageSize = pageSize })).ToList();

        return (items, total);
    }

    public async Task<int> CreateAsync(Conversation conversation)
    {
        using var conn = _db.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(
            """
            INSERT INTO Conversations (UserId, Title, CreatedAt)
            OUTPUT INSERTED.Id
            VALUES (@UserId, @Title, @CreatedAt)
            """,
            conversation);
    }

    public async Task<bool> UpdateTitleAsync(int id, string title)
    {
        using var conn = _db.CreateConnection();
        var rows = await conn.ExecuteAsync(
            "UPDATE Conversations SET Title = @Title, UpdatedAt = @Now WHERE Id = @Id",
            new { Title = title, Now = DateTime.UtcNow, Id = id });
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conn = _db.CreateConnection();
        var rows = await conn.ExecuteAsync(
            "DELETE FROM Conversations WHERE Id = @Id",
            new { Id = id });
        return rows > 0;
    }

    public async Task<Message> AddMessageAsync(Message message)
    {
        using var conn = _db.CreateConnection();
        message.Id = await conn.ExecuteScalarAsync<int>(
            """
            INSERT INTO Messages (ConversationId, Role, Content, TokensUsed, CreatedAt)
            OUTPUT INSERTED.Id
            VALUES (@ConversationId, @Role, @Content, @TokensUsed, @CreatedAt)
            """,
            message);

        await conn.ExecuteAsync(
            "UPDATE Conversations SET UpdatedAt = @Now WHERE Id = @ConversationId",
            new { Now = DateTime.UtcNow, message.ConversationId });

        return message;
    }

    public async Task<List<Message>> GetMessagesAsync(int conversationId)
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<Message>(
            "SELECT * FROM Messages WHERE ConversationId = @ConversationId ORDER BY CreatedAt",
            new { ConversationId = conversationId })).ToList();
    }
}
