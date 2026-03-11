using DGOL.API.Models;

namespace DGOL.API.Repositories;

public interface IConversationRepository
{
    Task<Conversation?> GetByIdAsync(int id);
    Task<(List<Conversation> Items, int Total)> GetByUserIdAsync(int userId, int page, int pageSize);
    Task<int> CreateAsync(Conversation conversation);
    Task<bool> UpdateTitleAsync(int id, string title);
    Task<bool> DeleteAsync(int id);
    Task<Message> AddMessageAsync(Message message);
    Task<List<Message>> GetMessagesAsync(int conversationId);
}
