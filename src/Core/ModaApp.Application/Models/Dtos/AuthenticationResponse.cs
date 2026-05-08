namespace ModaApp.Application.Models.Dtos;

public record AuthenticationResponse(string AccessToken, string RefreshToken, string TokenType, int ExpiresIn);
