using InstaConnect.Identity.Domain.Features.UserRoles.Helpers;
using InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Domain.Tests.Features.UserRoles.Assertions;
using InstaConnect.Identity.Domain.Tests.Features.UserRoles.Builders;
using InstaConnect.Identity.Domain.Tests.Unit.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Domain.Tests.Unit.Features.UserRoles.Services;

public class DeleteUserRoleCommandServiceUnitTests : BaseUserRoleDomainCommandUnitTest
{
	private readonly DeleteUserRoleCommandBuilderFactory _commandBuilderFactory;
	private readonly DeleteUserRoleCommandBuilder _commandBuilder;
	private readonly DeleteUserRoleCommand _command;

	private readonly UserRoleInclude _include;

	private readonly UserRoleCommandService _service;

	public DeleteUserRoleCommandServiceUnitTests()
	{
		_commandBuilderFactory = new();
		_commandBuilder = _commandBuilderFactory.Create(UserRole);
		_command = _commandBuilder.Build();

		_include = IncludeBuilderFactory.Create().WithUser().Build();

		_service = new(Mapper, EventPublisher, Factory, Repository, RoleRepository, NotificationService, IncludeBuilderFactory);

		Repository.SetupExistsByIdAsync(_command, CancellationToken);
		RoleRepository.SetupGetByIdAsync(_command, _include, UserRole, CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldThrowUserNotFoundException_WhenUserNotFound()
	{
		// Arrange
		Repository.RemoveExistsByIdAsync(_command, CancellationToken);

		// Assert
		await _service.ShouldThrowUserNotFoundExceptionAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldThrowUserRoleNotFoundException_WhenUserRoleNotFound()
	{
		// Arrange
		RoleRepository.RemoveGetByIdAsync(_command, _include, UserRole, CancellationToken);

		// Assert
		await _service.ShouldThrowUserRoleNotFoundExceptionAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheRepositoryExistsByIdAsync_WhenCommandIsValid()
	{
		// Act
		await _service.DeleteAsync(_command, CancellationToken);

		// Assert
		await Repository.ShouldHaveReceivedOneExistsByIdAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheRoleRepositoryGetByIdAsync_WhenCommandIsValid()
	{
		// Act
		await _service.DeleteAsync(_command, CancellationToken);

		// Assert
		await RoleRepository.ShouldHaveReceivedOneGetByIdAsync(_command, _include, CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheRoleRepositoryDeleteAsync_WhenCommandIsValid()
	{
		// Act
		await _service.DeleteAsync(_command, CancellationToken);

		// Assert
		await RoleRepository.ShouldHaveReceivedOneDeleteAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheEventPublisherPublishAsync_WhenCommandIsValid()
	{
		// Act
		await _service.DeleteAsync(_command, CancellationToken);

		// Assert
		await EventPublisher.ShouldHaveReceivedOnePublishAsync(_command, UserRole, CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldCallTheNotificationServiceDeletedAsync_WhenCommandIsValid()
	{
		// Act
		await _service.DeleteAsync(_command, CancellationToken);

		// Assert
		await NotificationService.ShouldHaveReceivedOneDeletedAsync(_command, UserRole, CancellationToken);
	}
}
