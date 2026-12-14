using InstaConnect.Identity.Presentation.Features.UserRoles.Controllers.v1;
using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Builders;
using InstaConnect.Identity.Presentation.Tests.Unit.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Presentation.Tests.Unit.Features.UserRoles.Controllers.v1;

public class AddUserRoleControllerUnitTests : BaseUserRolePresentationCommandUnitTest
{
	private readonly AddUserRoleApiRequestBuilderFactory _requestBuilderFactory;
	private readonly AddUserRoleApiRequestBuilder _requestBuilder;
	private readonly AddUserRoleApiRequest _request;

	private readonly UserRoleCommandController _controller;

	public AddUserRoleControllerUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(User);
		_request = _requestBuilder.Build();

		_controller = new(Mapper, Sender);

		Sender.SetupSendAsync(_request, UserRole, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldReturnCreatedStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await _controller.AddAsync(_request, CancellationToken);

		// Assert
		response.ShouldBeActionResultWithCreatedStatusCode();
	}

	[Fact]
	public async Task AddAsync_ShouldReturnResponse_WhenRequestIsValid()
	{
		// Act
		var response = await _controller.AddAsync(_request, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, UserRole);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheSenderSendAsync_WhenRequestIsValid()
	{
		// Act
		await _controller.AddAsync(_request, CancellationToken);

		// Assert
		await Sender.ShouldHaveReceivedOneSendAsync(_request, CancellationToken);
	}
}
