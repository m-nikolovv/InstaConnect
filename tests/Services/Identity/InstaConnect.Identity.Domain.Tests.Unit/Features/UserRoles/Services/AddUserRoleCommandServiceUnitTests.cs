using InstaConnect.Identity.Domain.Features.UserRoles.Helpers;
using InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Domain.Tests.Features.UserRoles.Assertions;
using InstaConnect.Identity.Domain.Tests.Features.UserRoles.Builders;
using InstaConnect.Identity.Domain.Tests.Unit.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Domain.Tests.Unit.Features.UserRoles.Services;

public class AddUserRoleCommandServiceUnitTests : BaseUserRoleDomainCommandUnitTest
{
	private readonly AddUserRoleCommandBuilderFactory _commandBuilderFactory;
	private readonly AddUserRoleCommandBuilder _commandBuilder;
	private readonly AddUserRoleCommand _command;

	private readonly UserRoleCommandService _service;

	public AddUserRoleCommandServiceUnitTests()
	{
		_commandBuilderFactory = new();
		_commandBuilder = _commandBuilderFactory.Create(User);
		_command = _commandBuilder.Build();

		_service = new(Mapper, EventPublisher, Factory, Repository, RoleRepository, NotificationService, IncludeBuilderFactory);

		Repository.SetupGetByIdAsync(_command, User, CancellationToken);
		Factory.SetupCreate(_command, UserRole);
		RoleRepository.RemoveGetByIdAsync(_command, UserRole, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldThrowUserNotFoundException_WhenUserNotFound()
	{
		// Arrange
		Repository.RemoveGetByIdAsync(_command, User, CancellationToken);

		// Assert
		await _service.ShouldThrowUserNotFoundExceptionAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldThrowUserRoleAlreadyExistsException_WhenUserRoleAlreadyExists()
	{
		// Arrange
		RoleRepository.SetupGetByIdAsync(_command, UserRole, CancellationToken);

		// Assert
		await _service.ShouldThrowUserRoleAlreadyExistsExceptionAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await _service.AddAsync(_command, CancellationToken);

		// Assert
		response.ShouldSatisfy(_command, UserRole);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheRepositoryGetByIdAsync_WhenCommandIsValid()
	{
		// Act
		await _service.AddAsync(_command, CancellationToken);

		// Assert
		await Repository.ShouldHaveReceivedOneGetByIdAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheFactoryCreate_WhenCommandIsValid()
	{
		// Act
		await _service.AddAsync(_command, CancellationToken);

		// Assert
		Factory.ShouldHaveReceivedOneCreate(_command);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheRoleRepositoryGetByIdAsync_WhenCommandIsValid()
	{
		// Act
		await _service.AddAsync(_command, CancellationToken);

		// Assert
		await RoleRepository.ShouldHaveReceivedOneGetByIdAsync(_command, UserRole, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheRoleRepositoryAddAsync_WhenCommandIsValid()
	{
		// Act
		await _service.AddAsync(_command, CancellationToken);

		// Assert
		await RoleRepository.ShouldHaveReceivedOneAddAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheEventPublisherPublishAsync_WhenCommandIsValid()
	{
		// Act
		await _service.AddAsync(_command, CancellationToken);

		// Assert
		await EventPublisher.ShouldHaveReceivedOnePublishAsync(_command, UserRole, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheNotificationServiceAddedAsync_WhenCommandIsValid()
	{
		// Act
		await _service.AddAsync(_command, CancellationToken);

		// Assert
		await NotificationService.ShouldHaveReceivedOneAddedAsync(_command, UserRole, CancellationToken);
	}
}
