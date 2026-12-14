namespace InstaConnect.Identity.Application.Features.RefreshTokens.Commands.Delete;

public record DeleteRefreshTokenCommandRequest(string Id, string Value) : ICommandRequest;
