namespace DGOL.API.DTOs;

public record UserRegisterDto(
    string Username,
    string Email,
    string Password
);

public record UserLoginDto(
    string Email,
    string Password
);

public record UserResponseDto(
    int Id,
    string Username,
    string Email,
    string Role,
    bool IsActive,
    DateTime CreatedAt
);

public record AuthResponseDto(
    string Token,
    UserResponseDto User
);
