using InstaConnect.Identity.Application.Features.UserRoles.Commands.Delete;

namespace InstaConnect.Identity.Application.Tests.Unit.Features.UserRoles.Handlers.Delete;

public class DeleteUserRoleCommandHandlerUnitTests : BaseUserRoleApplicationCommandUnitTest
{
	private readonly DeleteUserRoleCommandRequestBuilderFactory _requestBuilderFactory;
	private readonly DeleteUserRoleCommandRequestBuilder _requestBuilder;
	private readonly DeleteUserRoleCommandRequest _request;

	private readonly DeleteUserRoleCommandHandler _handler;

	public DeleteUserRoleCommandHandlerUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(UserRole);
		_request = _requestBuilder.Build();

		_handler = new(Mapper, Service);
	}

	[Fact]
	public async Task Handle_ShouldCallTheServiceDeleteAsync_WhenRequestIsValid()
	{
		// Act
		await _handler.Handle(_request, CancellationToken);

		// Assert
		await Service.ShouldHaveReceivedOneDeleteAsync(_request, CancellationToken);
	}
}
