using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Identity.Application.Features.UserRoles.Commands.Add;
using InstaConnect.Identity.Application.Tests.Features.UserRoles.Builders;
using InstaConnect.Identity.Application.Tests.Integration.Features.UserRoles.Utilities;
using InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.Roles;

namespace InstaConnect.Identity.Application.Tests.Integration.Features.UserRoles.Handlers;

public class AddUserRoleCommandHandlerIntegrationTests : BaseUserRoleApplicationCommandIntegrationTest
{
	private readonly AddUserRoleCommandRequestBuilderFactory _requestBuilderFactory;
	private readonly AddUserRoleCommandRequestBuilder _requestBuilder;
	private readonly AddUserRoleCommandRequest _request;

	public AddUserRoleCommandHandlerIntegrationTests(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(User);
		_request = _requestBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupAddUserRoleAsync(Users, CancellationToken);
		await base.InitializeAsync();
	}

	[Theory]
	[UserIdNullWithMessageData]
	[UserIdEmptyWithMessageData]
	[UserIdTooShortWithMessageData]
	[UserIdTooLongWithMessageData]
	public async Task SendAsync_ShouldThrowValidationException_WhenIdIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Assert
		await Sender.ShouldThrowInvalidValidationExceptionForIdAsync(request, messageTransformer, CancellationToken);
	}

	[Theory]
	[UserRoleRoleEmptyWithMessageData]
	public async Task SendAsync_ShouldThrowValidationException_WhenRoleIsInvalid(
		IEnumTransformer<Role> transformer, IEnumMessageTransformer<Role> messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithRole(transformer).Build();

		// Assert
		await Sender.ShouldThrowInvalidValidationExceptionForRoleAsync(request, messageTransformer, CancellationToken);
	}

	[Fact]
	public async Task SendAsync_ShouldThrowUserNotFoundException_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Assert
		await Sender.ShouldThrowUserNotFoundExceptionAsync(_request, CancellationToken);
	}

	[Fact]
	public async Task SendAsync_ShouldThrowUserRoleAlreadyExistsException_WhenUserRoleAlreadyExists()
	{
		// Arrange
		await ServiceScope.AddAsync(UserRole, CancellationToken);

		// Assert
		await Sender.ShouldThrowUserRoleAlreadyExistsExceptionAsync(_request, CancellationToken);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldThrowUserRoleAlreadyExistsException_WhenUserRoleAlreadyExistsAndIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		await ServiceScope.AddAsync(UserRole, CancellationToken);
		var request = _requestBuilder.WithId(transformer).Build();

		// Assert
		await Sender.ShouldThrowUserRoleAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Fact]
	public async Task SendAsync_ShouldReturnResponse_WhenRequestIsValid()
	{
		// Act
		var response = await Sender.SendAsync(_request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, userRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldReturnResponse_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, userRole);
	}

	[Fact]
	public async Task SendAsync_ShouldAddUserRole_WhenRequestIsValid()
	{
		// Act
		var response = await Sender.SendAsync(_request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		userRole.ShouldSatisfy(_request);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldAddUserRole_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		userRole.ShouldSatisfy(_request);
	}

	[Fact]
	public async Task SendAsync_ShouldPublishUserRoleAddedEvent_WhenRequestIsValid()
	{
		// Act
		var response = await Sender.SendAsync(_request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var eventRequest = await RoleEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_request, userRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldPublishUserRoleAddedEvent_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var eventRequest = await RoleEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, userRole);
	}

	[Fact]
	public async Task SendAsync_ShouldPublishUserRoleAddedNotification_WhenRequestIsValid()
	{
		// Act
		var response = await Sender.SendAsync(_request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var notificationRequest = await RoleNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_request, userRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldPublishUserRoleAddedNotification_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var notificationRequest = await RoleNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, userRole);
	}
}
