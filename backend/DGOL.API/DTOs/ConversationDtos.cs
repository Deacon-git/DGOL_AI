namespace DGOL.API.DTOs;

public record CreateConversationDto(
    string Title
);

public record ConversationResponseDto(
    int Id,
    int UserId,
    string Title,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    List<MessageResponseDto> Messages
);

public record MessageResponseDto(
    int Id,
    int ConversationId,
    string Role,
    string Content,
    int? TokensUsed,
    DateTime CreatedAt
);

public record SendMessageDto(
    string Content
);

public record PagedResult<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize
);
