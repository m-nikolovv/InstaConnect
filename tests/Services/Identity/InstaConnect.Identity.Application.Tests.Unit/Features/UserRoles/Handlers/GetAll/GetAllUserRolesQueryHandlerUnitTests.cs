using InstaConnect.Identity.Application.Features.UserRoles.Queries.GetAll;

namespace InstaConnect.Identity.Application.Tests.Unit.Features.UserRoles.Handlers.GetAll;

public class GetAllUserRolesQueryHandlerUnitTests : BaseUserRoleApplicationQueryUnitTest
{
	private readonly GetAllUserRolesQueryRequestBuilderFactory _requestBuilderFactory;
	private readonly GetAllUserRolesQueryRequestBuilder _requestBuilder;
	private readonly GetAllUserRolesQueryRequest _request;

	private readonly GetAllUserRolesQueryHandler _handler;

	public GetAllUserRolesQueryHandlerUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(UserRole, UserId);
		_request = _requestBuilder.Build();

		_handler = new(Mapper, Service);

		Service.SetupGetAllAsync(_request, User, UserRoles, CancellationToken);
	}

	[Fact]
	public async Task Handle_ShouldReturnResponse_WhenRequestIsValid()
	{
		// Act
		var response = await _handler.Handle(_request, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, User, UserRoles);
	}

	[Fact]
	public async Task Handle_ShouldCallTheServiceGetAllAsync_WhenRequestIsValid()
	{
		// Act
		await _handler.Handle(_request, CancellationToken);

		// Assert
		await Service.ShouldHaveReceivedOneGetAllAsync(_request, CancellationToken);
	}
}
