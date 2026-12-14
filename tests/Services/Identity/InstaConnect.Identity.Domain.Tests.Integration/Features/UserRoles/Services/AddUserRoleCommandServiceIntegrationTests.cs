using InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Domain.Tests.Features.UserRoles.Assertions;
using InstaConnect.Identity.Domain.Tests.Features.UserRoles.Builders;
using InstaConnect.Identity.Domain.Tests.Integration.Features.UserRoles.Utilities;
using InstaConnect.Identity.Tests.Features.UserRoles.Assertions;

namespace InstaConnect.Identity.Domain.Tests.Integration.Features.UserRoles.Services;

public class AddUserRoleCommandServiceIntegrationTests : BaseUserRoleDomainCommandIntegrationTest
{
	private readonly AddUserRoleCommandBuilderFactory _commandBuilderFactory;
	private readonly AddUserRoleCommandBuilder _commandBuilder;
	private readonly AddUserRoleCommand _command;

	public AddUserRoleCommandServiceIntegrationTests(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_commandBuilderFactory = new();
		_commandBuilder = _commandBuilderFactory.Create(User);
		_command = _commandBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupAddUserRoleAsync(Users, CancellationToken);
		await base.InitializeAsync();
	}

	[Fact]
	public async Task AddAsync_ShouldThrowUserNotFoundException_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Assert
		await Service.ShouldThrowUserNotFoundExceptionAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldThrowUserRoleAlreadyExistsException_WhenUserRoleAlreadyExists()
	{
		// Arrange
		await ServiceScope.AddAsync(UserRole, CancellationToken);

		// Assert
		await Service.ShouldThrowUserRoleAlreadyExistsExceptionAsync(_command, CancellationToken);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldThrowUserRoleAlreadyExistsException_WhenUserRoleAlreadyExistsAndIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		await ServiceScope.AddAsync(UserRole, CancellationToken);
		var command = _commandBuilder.WithId(transformer).Build();

		// Assert
		await Service.ShouldThrowUserRoleAlreadyExistsExceptionAsync(command, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await Service.AddAsync(_command, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(_command, userRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldReturnResponse_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, userRole);
	}

	[Fact]
	public async Task AddAsync_ShouldAddUserRole_WhenCommandIsValid()
	{
		// Act
		var response = await Service.AddAsync(_command, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		userRole.ShouldSatisfy(_command);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldAddUserRole_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		userRole.ShouldSatisfy(command);
	}

	[Fact]
	public async Task AddAsync_ShouldPublishUserRoleAddedEvent_WhenCommandIsValid()
	{
		// Act
		var response = await Service.AddAsync(_command, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var eventRequest = await RoleEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_command, userRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishUserRoleAddedEvent_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var eventRequest = await RoleEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(command, userRole);
	}

	[Fact]
	public async Task AddAsync_ShouldPublishUserRoleAddedNotification_WhenCommandIsValid()
	{
		// Act
		var response = await Service.AddAsync(_command, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var notificationRequest = await RoleNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_command, userRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishUserRoleAddedNotification_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var notificationRequest = await RoleNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(command, userRole);
	}
}
