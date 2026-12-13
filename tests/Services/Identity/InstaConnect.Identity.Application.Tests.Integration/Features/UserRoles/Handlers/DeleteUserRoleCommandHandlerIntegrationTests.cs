using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Identity.Application.Features.UserRoles.Commands.Delete;
using InstaConnect.Identity.Application.Tests.Features.UserRoles.Builders;
using InstaConnect.Identity.Application.Tests.Integration.Features.UserRoles.Utilities;
using InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.Roles;

namespace InstaConnect.Identity.Application.Tests.Integration.Features.UserRoles.Handlers;

public class DeleteUserRoleCommandHandlerIntegrationTests : BaseUserRoleApplicationCommandIntegrationTest
{
	private readonly DeleteUserRoleCommandRequestBuilderFactory _requestBuilderFactory;
	private readonly DeleteUserRoleCommandRequestBuilder _requestBuilder;
	private readonly DeleteUserRoleCommandRequest _request;

	public DeleteUserRoleCommandHandlerIntegrationTests(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(UserRole);
		_request = _requestBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupDeleteUserRoleAsync(
			Users,
			UserRole,
			CancellationToken);
		await ServiceScope.SetupDeleteUserRoleCacheAsync(UserRole, UserId, CancellationToken);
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
	public async Task SendAsync_ShouldThrowUserRoleNotFoundException_WhenUserRoleNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(UserRole, CancellationToken);

		// Assert
		await Sender.ShouldThrowUserRoleNotFoundExceptionAsync(_request, CancellationToken);
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteUserRole_WhenRequestIsValid()
	{
		// Act
		await Sender.SendAsync(_request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(UserRoleId, CancellationToken);

		// Assert
		userRole.ShouldBeNull();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldDeleteUserRole_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(UserRoleId, CancellationToken);

		// Assert
		userRole.ShouldBeNull();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserRole_WhenRequestIsValid()
	{
		// Act
		await Sender.SendAsync(_request, CancellationToken);
		var cachedUserRole = await ServiceScope.GetCacheByIdAsync(UserRoleId, UserId, CancellationToken);

		// Assert
		cachedUserRole.ShouldBeNull();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserRole_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserRole = await ServiceScope.GetCacheByIdAsync(UserRoleId, UserId, CancellationToken);

		// Assert
		cachedUserRole.ShouldBeNull();
	}

	[Fact]
	public async Task SendAsync_ShouldPublishUserRoleDeletedEvent_WhenRequestIsValid()
	{
		// Act
		await Sender.SendAsync(_request, CancellationToken);
		var eventRequest = await RoleEventClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_request, UserRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldPublishUserRoleDeletedEvent_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var eventRequest = await RoleEventClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, UserRole);
	}

	[Fact]
	public async Task SendAsync_ShouldPublishUserRoleDeletedNotification_WhenRequestIsValid()
	{
		// Act
		await Sender.SendAsync(_request, CancellationToken);
		var notificationRequest = await RoleNotificationClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_request, UserRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldPublishUserRoleDeletedNotification_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var notificationRequest = await RoleNotificationClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, UserRole);
	}
}
