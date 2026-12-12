using InstaConnect.Identity.Presentation.Features.UserRoles.Controllers.v1;
using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Builders;
using InstaConnect.Identity.Presentation.Tests.Unit.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Presentation.Tests.Unit.Features.UserRoles.Controllers.v1;

public class GetAllUserRolesControllerUnitTests : BaseUserRolePresentationQueryUnitTest
{
	private readonly GetAllUserRolesApiRequestBuilderFactory _requestBuilderFactory;
	private readonly GetAllUserRolesApiRequestBuilder _requestBuilder;
	private readonly GetAllUserRolesApiRequest _request;

	private readonly UserRoleQueryController _controller;

	public GetAllUserRolesControllerUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(UserRole, UserId);
		_request = _requestBuilder.Build();

		_controller = new(Mapper, Sender);

		Sender.SetupSendAsync(_request, User, UserRoles, CancellationToken);
	}

	[Fact]
	public async Task GetAllAsync_ShouldReturnOkStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await _controller.GetAllAsync(_request, CancellationToken);

		// Assert
		response.ShouldBeActionResultWithOkStatusCode();
	}

	[Fact]
	public async Task GetAllAsync_ShouldReturnResponse_WhenRequestIsValid()
	{
		// Act
		var response = await _controller.GetAllAsync(_request, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, User, UserRoles);
	}

	[Fact]
	public async Task GetAllAsync_ShouldCallTheSenderSendAsync_WhenRequestIsValid()
	{
		// Act
		await _controller.GetAllAsync(_request, CancellationToken);

		// Assert
		await Sender.ShouldHaveReceivedOneSendAsync(_request, CancellationToken);
	}
}
