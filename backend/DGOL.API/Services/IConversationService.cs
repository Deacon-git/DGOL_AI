using DGOL.API.DTOs;

namespace DGOL.API.Services;

public interface IConversationService
{
    Task<ConversationResponseDto> CreateAsync(int userId, CreateConversationDto dto);
    Task<PagedResult<ConversationResponseDto>> GetAllAsync(int userId, int page, int pageSize);
    Task<ConversationResponseDto> GetByIdAsync(int id, int userId);
    Task<bool> DeleteAsync(int id, int userId);
    Task<MessageResponseDto> SendMessageAsync(int conversationId, int userId, SendMessageDto dto);
}
