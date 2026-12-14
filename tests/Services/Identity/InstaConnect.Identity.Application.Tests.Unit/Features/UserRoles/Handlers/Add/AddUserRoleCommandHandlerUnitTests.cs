using InstaConnect.Identity.Application.Features.UserRoles.Commands.Add;

namespace InstaConnect.Identity.Application.Tests.Unit.Features.UserRoles.Handlers.Add;

public class AddUserRoleCommandHandlerUnitTests : BaseUserRoleApplicationCommandUnitTest
{
	private readonly AddUserRoleCommandRequestBuilderFactory _requestBuilderFactory;
	private readonly AddUserRoleCommandRequestBuilder _requestBuilder;
	private readonly AddUserRoleCommandRequest _request;

	private readonly AddUserRoleCommandHandler _handler;

	public AddUserRoleCommandHandlerUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(User);
		_request = _requestBuilder.Build();

		_handler = new(Mapper, Service);

		Service.SetupAddAsync(_request, UserRole, CancellationToken);
	}

	[Fact]
	public async Task Handle_ShouldReturnResponse_WhenRequestIsValid()
	{
		// Act
		var response = await _handler.Handle(_request, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, UserRole);
	}

	[Fact]
	public async Task Handle_ShouldCallTheServiceAddAsync_WhenRequestIsValid()
	{
		// Act
		await _handler.Handle(_request, CancellationToken);

		// Assert
		await Service.ShouldHaveReceivedOneAddAsync(_request, CancellationToken);
	}
}
