using InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Domain.Tests.Features.UserRoles.Assertions;
using InstaConnect.Identity.Domain.Tests.Features.UserRoles.Builders;
using InstaConnect.Identity.Domain.Tests.Integration.Features.UserRoles.Utilities;
using InstaConnect.Identity.Tests.Features.UserRoles.Assertions;

namespace InstaConnect.Identity.Domain.Tests.Integration.Features.UserRoles.Services;

public class DeleteUserRoleCommandServiceIntegrationTests : BaseUserRoleDomainCommandIntegrationTest
{
	private readonly DeleteUserRoleCommandBuilderFactory _commandBuilderFactory;
	private readonly DeleteUserRoleCommandBuilder _commandBuilder;
	private readonly DeleteUserRoleCommand _command;

	public DeleteUserRoleCommandServiceIntegrationTests(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_commandBuilderFactory = new();
		_commandBuilder = _commandBuilderFactory.Create(UserRole);
		_command = _commandBuilder.Build();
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

	[Fact]
	public async Task DeleteAsync_ShouldThrowUserNotFoundException_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Assert
		await Service.ShouldThrowUserNotFoundExceptionAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldThrowUserRoleNotFoundException_WhenUserRoleNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(UserRole, CancellationToken);

		// Assert
		await Service.ShouldThrowUserRoleNotFoundExceptionAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteUserRole_WhenCommandIsValid()
	{
		// Act
		await Service.DeleteAsync(_command, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(UserRoleId, CancellationToken);

		// Assert
		userRole.ShouldBeNull();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteUserRole_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		await Service.DeleteAsync(command, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(UserRoleId, CancellationToken);

		// Assert
		userRole.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedUserRole_WhenCommandIsValid()
	{
		// Act
		await Service.DeleteAsync(_command, CancellationToken);
		var cachedUserRole = await ServiceScope.GetCacheByIdAsync(UserRoleId, UserId, CancellationToken);

		// Assert
		cachedUserRole.ShouldBeNull();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedUserRole_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		await Service.DeleteAsync(command, CancellationToken);
		var cachedUserRole = await ServiceScope.GetCacheByIdAsync(UserRoleId, UserId, CancellationToken);

		// Assert
		cachedUserRole.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldPublishUserRoleDeletedEvent_WhenCommandIsValid()
	{
		// Act
		await Service.DeleteAsync(_command, CancellationToken);
		var eventRequest = await RoleEventClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_command, UserRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldPublishUserRoleDeletedEvent_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		await Service.DeleteAsync(command, CancellationToken);
		var eventRequest = await RoleEventClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(command, UserRole);
	}

	[Fact]
	public async Task DeleteAsync_ShouldPublishUserRoleDeletedNotification_WhenCommandIsValid()
	{
		// Act
		await Service.DeleteAsync(_command, CancellationToken);
		var notificationRequest = await RoleNotificationClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_command, UserRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldPublishUserRoleDeletedNotification_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		await Service.DeleteAsync(command, CancellationToken);
		var notificationRequest = await RoleNotificationClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(command, UserRole);
	}
}
