using InstaConnect.Identity.Presentation.Features.UserRoles.Controllers.v1;
using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Builders;
using InstaConnect.Identity.Presentation.Tests.Unit.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Presentation.Tests.Unit.Features.UserRoles.Controllers.v1;


public class DeleteUserRoleControllerUnitTests : BaseUserRolePresentationCommandUnitTest
{
	private readonly DeleteUserRoleApiRequestBuilderFactory _requestBuilderFactory;
	private readonly DeleteUserRoleApiRequestBuilder _requestBuilder;
	private readonly DeleteUserRoleApiRequest _request;

	private readonly UserRoleCommandController _controller;

	public DeleteUserRoleControllerUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(UserRole);
		_request = _requestBuilder.Build();

		_controller = new(Mapper, Sender);
	}

	[Fact]
	public async Task DeleteAsync_ShouldReturnNoContentStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await _controller.DeleteAsync(_request, CancellationToken);

		// Assert
		response.ShouldBeActionResultWithNoContentStatusCode();
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheSenderSendAsync_WhenRequestIsValid()
	{
		// Act
		await _controller.DeleteAsync(_request, CancellationToken);

		// Assert
		await Sender.ShouldHaveReceivedOneSendAsync(_request, CancellationToken);
	}
}
