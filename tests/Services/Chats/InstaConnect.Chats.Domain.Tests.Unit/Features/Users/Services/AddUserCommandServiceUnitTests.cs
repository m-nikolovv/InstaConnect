using InstaConnect.Chats.Domain.Features.Users.Helpers;
using InstaConnect.Chats.Domain.Features.Users.Models.Requests;
using InstaConnect.Chats.Domain.Tests.Features.Users.Assertions;
using InstaConnect.Chats.Domain.Tests.Features.Users.Builders;
using InstaConnect.Chats.Domain.Tests.Unit.Features.Users.Utilities;

namespace InstaConnect.Chats.Domain.Tests.Unit.Features.Users.Services;

public class AddUserCommandServiceUnitTests : BaseUserDomainCommandUnitTest
{
	private readonly AddUserCommandBuilderFactory _commandBuilderFactory;
	private readonly AddUserCommandBuilder _commandBuilder;
	private readonly AddUserCommand _command;

	private readonly UserCommandService _service;

	public AddUserCommandServiceUnitTests()
	{
		_commandBuilderFactory = new();
		_commandBuilder = _commandBuilderFactory.Create();
		_command = _commandBuilder.Build();

		_service = new(UserFactory, UserRepository);

		UserFactory.SetupCreate(_command, ParticipantOne);
		UserRepository.SetupIsNameUniqueAsync(_command, ParticipantOne, CancellationToken);
		UserRepository.SetupIsEmailUniqueAsync(_command, ParticipantOne, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldThrowUserAlreadyExistsException_WhenUserAlreadyExists()
	{
		// Arrange
		var command = _commandBuilder.WithId(ParticipantOneId).Build();
		UserRepository.SetupExistsByIdAsync(command, ParticipantOne, CancellationToken);

		// Assert
		await _service.ShouldThrowUserAlreadyExistsExceptionAsync(command, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldThrowUserEmailAlreadyExistsException_WhenUserEmailAlreadyExists()
	{
		// Arrange
		var command = _commandBuilder.WithEmail(ParticipantOne.Email).Build();
		UserRepository.RemoveIsEmailUniqueAsync(command, ParticipantOne, CancellationToken);

		// Assert
		await _service.ShouldThrowUserEmailAlreadyExistsExceptionAsync(command, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldThrowUserNameAlreadyExistsException_WhenUserNameAlreadyExists()
	{
		// Arrange
		var command = _commandBuilder.WithName(ParticipantOne.Name).Build();
		UserRepository.RemoveIsNameUniqueAsync(command, ParticipantOne, CancellationToken);

		// Assert
		await _service.ShouldThrowUserNameAlreadyExistsExceptionAsync(command, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await _service.AddAsync(_command, CancellationToken);

		// Assert
		response.ShouldSatisfy(_command, ParticipantOne);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheUserFactoryCreate_WhenCommandIsValid()
	{
		// Act
		await _service.AddAsync(_command, CancellationToken);

		// Assert
		UserFactory.ShouldHaveReceivedOneCreate(_command);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheUserRepositoryAddAsync_WhenCommandIsValid()
	{
		// Act
		await _service.AddAsync(_command, CancellationToken);

		// Assert
		await UserRepository.ShouldHaveReceivedOneAddAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheUserRepositoryExistsByIdAsync_WhenCommandIsValid()
	{
		// Act
		await _service.AddAsync(_command, CancellationToken);

		// Assert
		await UserRepository.ShouldHaveReceivedOneExistsByIdAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheUserRepositoryIsNameUniqueAsync_WhenCommandIsValid()
	{
		// Act
		await _service.AddAsync(_command, CancellationToken);

		// Assert
		await UserRepository.ShouldHaveReceivedOneIsNameUniqueAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheUserRepositoryIsEmailUniqueAsync_WhenCommandIsValid()
	{
		// Act
		await _service.AddAsync(_command, CancellationToken);

		// Assert
		await UserRepository.ShouldHaveReceivedOneIsEmailUniqueAsync(_command, CancellationToken);
	}
}
