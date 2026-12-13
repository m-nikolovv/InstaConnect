using InstaConnect.Chats.Domain.Features.Users.Models.Requests;
using InstaConnect.Chats.Domain.Tests.Features.Users.Assertions;
using InstaConnect.Chats.Domain.Tests.Features.Users.Builders;
using InstaConnect.Chats.Domain.Tests.Integration.Features.Users.Utilities;
using InstaConnect.Chats.Tests.Features.Users.DataAttributes.Email;
using InstaConnect.Chats.Tests.Features.Users.DataAttributes.Name;
using InstaConnect.Chats.Tests.Features.Users.DataAttributes.ProfileImage;

namespace InstaConnect.Chats.Domain.Tests.Integration.Features.Users.Services;

public class UpdateUserCommandServiceIntegrationTests : BaseUserDomainCommandIntegrationTest
{
	private readonly UpdateUserCommandBuilderFactory _commandBuilderFactory;
	private readonly UpdateUserCommandBuilder _commandBuilder;
	private readonly UpdateUserCommand _command;

	public UpdateUserCommandServiceIntegrationTests(ChatsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_commandBuilderFactory = new();
		_commandBuilder = _commandBuilderFactory.Create(ParticipantOne);
		_command = _commandBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupUpdateUserAsync(ParticipantOnes, CancellationToken);
		await ServiceScope.SetupUpdateUserCacheAsync(
			ParticipantOne,
			Chats,
			ChatMessages,
			ParticipantOneId,
			CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldThrowUserNotFoundException_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(ParticipantOne, CancellationToken);

		// Assert
		await UserService.ShouldThrowUserNotFoundExceptionAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldThrowUserEmailAlreadyExistsException_WhenUserEmailAlreadyExists()
	{
		// Arrange
		var email = ParticipantOnes.FirstNot(ParticipantOne).Email;
		var command = _commandBuilder.WithEmail(email).Build();

		// Assert
		await UserService.ShouldThrowUserEmailAlreadyExistsExceptionAsync(command, CancellationToken);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldThrowUserEmailAlreadyExistsException_WhenUserEmailAlreadyExistsAndEmailIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var email = ParticipantOnes.FirstNot(ParticipantOne).Email;
		var command = _commandBuilder.WithEmail(email, transformer).Build();

		// Assert
		await UserService.ShouldThrowUserEmailAlreadyExistsExceptionAsync(command, CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldThrowUserNameAlreadyExistsException_WhenUserNameAlreadyExists()
	{
		// Arrange
		var name = ParticipantOnes.FirstNot(ParticipantOne).Name;
		var command = _commandBuilder.WithName(name).Build();

		// Assert
		await UserService.ShouldThrowUserNameAlreadyExistsExceptionAsync(command, CancellationToken);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldThrowUserNameAlreadyExistsException_WhenUserNameAlreadyExistsAndNameIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var name = ParticipantOnes.FirstNot(ParticipantOne).Name;
		var command = _commandBuilder.WithName(name, transformer).Build();

		// Assert
		await UserService.ShouldThrowUserNameAlreadyExistsExceptionAsync(command, CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await UserService.UpdateAsync(_command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(_command, user);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task UpdateAsync_ShouldReturnResponse_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, user);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldReturnResponse_WhenCommandAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, user);
	}

	[Fact]
	public async Task UpdateAsync_ShouldReturnResponse_WhenNameHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithName(ParticipantOne.Name).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, user);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldReturnResponse_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(ParticipantOne.Name, transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, user);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldReturnResponse_WhenCommandAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, user);
	}

	[Fact]
	public async Task UpdateAsync_ShouldReturnResponse_WhenEmailHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithEmail(ParticipantOne.Email).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, user);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldReturnResponse_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(ParticipantOne.Email, transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, user);
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task UpdateAsync_ShouldReturnResponse_WhenCommandAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithProfileImage(transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, user);
	}

	[Fact]
	public async Task UpdateAsync_ShouldUpdateUser_WhenCommandIsValid()
	{
		// Act
		var response = await UserService.UpdateAsync(_command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(_command);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task UpdateAsync_ShouldUpdateUser_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(command);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldUpdateUser_WhenCommandAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(command);
	}

	[Fact]
	public async Task UpdateAsync_ShouldUpdateUser_WhenNameHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithName(ParticipantOne.Name).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(command);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldUpdateUser_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(ParticipantOne.Name, transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(command);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldUpdateUser_WhenCommandAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(command);
	}

	[Fact]
	public async Task UpdateAsync_ShouldUpdateUser_WhenEmailHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithEmail(ParticipantOne.Email).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(command);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldUpdateUser_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(ParticipantOne.Email, transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(command);
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task UpdateAsync_ShouldUpdateUser_WhenCommandAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithProfileImage(transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(command);
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenCommandIsValid()
	{
		// Act
		await UserService.UpdateAsync(_command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOneId, ParticipantOneId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOneId, ParticipantOneId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenCommandAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOneId, ParticipantOneId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenNameHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithName(ParticipantOne.Name).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOneId, ParticipantOneId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(ParticipantOne.Name, transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOneId, ParticipantOneId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenCommandAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOneId, ParticipantOneId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenEmailHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithEmail(ParticipantOne.Email).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOneId, ParticipantOneId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(ParticipantOne.Email, transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOneId, ParticipantOneId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenCommandAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithProfileImage(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOneId, ParticipantOneId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserChats_WhenCommandIsValid()
	{
		// Act
		await UserService.UpdateAsync(_command, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserChats_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserChats_WhenCommandAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserChats_WhenNameHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithName(ParticipantOne.Name).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserChats_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(ParticipantOne.Name, transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserChats_WhenCommandAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserChats_WhenEmailHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithEmail(ParticipantOne.Email).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserChats_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(ParticipantOne.Email, transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task UpdateAsync_ShouldDeleteCachedUserChats_WhenCommandAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithProfileImage(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserChatsChatMessages_WhenCommandIsValid()
	{
		// Act
		await UserService.UpdateAsync(_command, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatsChatMessageIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserChatsChatMessages_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatsChatMessageIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserChatsChatMessages_WhenCommandAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatsChatMessageIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserChatsChatMessages_WhenNameHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithName(ParticipantOne.Name).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatsChatMessageIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserChatsChatMessages_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(ParticipantOne.Name, transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatsChatMessageIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserChatsChatMessages_WhenCommandAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatsChatMessageIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserChatsChatMessages_WhenEmailHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithEmail(ParticipantOne.Email).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatsChatMessageIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserChatsChatMessages_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(ParticipantOne.Email, transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatsChatMessageIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task UpdateAsync_ShouldDeleteCachedUserChatsChatMessages_WhenCommandAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithProfileImage(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOneChatsChatMessageIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}
}
