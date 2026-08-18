namespace UserService.Application.DTOs;

public record UserDto(Guid Id, string FirstName, string LastName, string Email, DateTime CreatedAt);

public record CreateUserDto(string FirstName, string LastName, string Email);

public record UpdateUserDto(string FirstName, string LastName);