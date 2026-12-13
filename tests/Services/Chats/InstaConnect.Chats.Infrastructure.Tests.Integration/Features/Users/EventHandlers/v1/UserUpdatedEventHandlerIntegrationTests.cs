using InstaConnect.Chats.Infrastructure.Features.Users.EventHandlers;
using InstaConnect.Chats.Infrastructure.Tests.Features.Users.Builders;
using InstaConnect.Chats.Infrastructure.Tests.Features.Users.Utilities;
using InstaConnect.Chats.Tests.Features.Users.DataAttributes.Email;
using InstaConnect.Chats.Tests.Features.Users.DataAttributes.FirstName;
using InstaConnect.Chats.Tests.Features.Users.DataAttributes.LastName;
using InstaConnect.Chats.Tests.Features.Users.DataAttributes.ProfileImage;
using InstaConnect.Chats.Tests.Features.Users.DataAttributes.UpdatedAtUtc;
using InstaConnect.Common.Infrastructure.Tests.Features.Utilities;
using InstaConnect.Common.Tests.Features.DataAttributes.DateTimeOffsets.Base;
using InstaConnect.Identity.Events.Features.Users;

namespace InstaConnect.Chats.Infrastructure.Tests.Integration.Features.Users.EventHandlers.v1;

public class UserUpdatedEventHandlerIntegrationTests : BaseUserInfrastructureEventHandlerIntegrationTest
{
	private readonly UserUpdatedEventRequestBuilderFactory _requestBuilderFactory;
	private readonly UserUpdatedEventRequestBuilder _requestBuilder;
	private readonly UserUpdatedEventRequest _request;

	private readonly UserUpdatedEventHandler _handler;

	public UserUpdatedEventHandlerIntegrationTests(ChatsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(ParticipantOne);
		_request = _requestBuilder.Build();

		_handler = ServiceScope.GetUserUpdatedEventHandler();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupUpdateUserAsync(ParticipantOnes, CancellationToken);
		await ServiceScope.SetupUpdateUserCacheAsync(
			ParticipantOne,
			Chats,
			ChatMessages,
			CancellationToken);
		await base.InitializeAsync();
	}

	[Theory]
	[UserIdNullWithMessageData]
	[UserIdEmptyWithMessageData]
	[UserIdTooShortWithMessageData]
	[UserIdTooLongWithMessageData]
	public async Task Consume_ShouldThrowValidationException_WhenIdIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Assert
		await _handler.ShouldThrowInvalidValidationExceptionForIdAsync(request, messageTransformer, CancellationToken);
	}

	[Theory]
	[UserNameNullWithMessageData]
	[UserNameEmptyWithMessageData]
	[UserNameTooShortWithMessageData]
	[UserNameTooLongWithMessageData]
	public async Task Consume_ShouldThrowValidationException_WhenNameIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Assert
		await _handler.ShouldThrowInvalidValidationExceptionForNameAsync(request, messageTransformer, CancellationToken);
	}

	[Theory]
	[UserFirstNameNullWithMessageData]
	[UserFirstNameEmptyWithMessageData]
	[UserFirstNameTooShortWithMessageData]
	[UserFirstNameTooLongWithMessageData]
	public async Task Consume_ShouldThrowValidationException_WhenFirstNameIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithFirstName(transformer).Build();

		// Assert
		await _handler.ShouldThrowInvalidValidationExceptionForFirstNameAsync(request, messageTransformer, CancellationToken);
	}

	[Theory]
	[UserLastNameNullWithMessageData]
	[UserLastNameEmptyWithMessageData]
	[UserLastNameTooShortWithMessageData]
	[UserLastNameTooLongWithMessageData]
	public async Task Consume_ShouldThrowValidationException_WhenLastNameIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithLastName(transformer).Build();

		// Assert
		await _handler.ShouldThrowInvalidValidationExceptionForLastNameAsync(request, messageTransformer, CancellationToken);
	}

	[Theory]
	[UserEmailNullWithMessageData]
	[UserEmailEmptyWithMessageData]
	[UserEmailTooShortWithMessageData]
	[UserEmailTooLongWithMessageData]
	[UserEmailInvalidWithMessageData]
	public async Task Consume_ShouldThrowValidationException_WhenEmailIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Assert
		await _handler.ShouldThrowInvalidValidationExceptionForEmailAsync(request, messageTransformer, CancellationToken);
	}

	[Theory]
	[UserProfileImageTooLongWithMessageData]
	public async Task Consume_ShouldThrowValidationException_WhenProfileImageIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Assert
		await _handler.ShouldThrowInvalidValidationExceptionForProfileImageAsync(request, messageTransformer, CancellationToken);
	}

	[Theory]
	[UserUpdatedAtUtcEmptyWithMessageData]
	public async Task Consume_ShouldThrowValidationException_WhenUpdatedAtUtcIsInvalid(
		IDateTimeOffsetTransformer transformer, IDateTimeOffsetMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithUpdatedAtUtc(transformer).Build();

		// Assert
		await _handler.ShouldThrowInvalidValidationExceptionForUpdatedAtUtcAsync(request, messageTransformer, CancellationToken);
	}

	[Fact]
	public async Task Consume_ShouldThrowUserNotFoundException_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(ParticipantOne, CancellationToken);

		// Assert
		await _handler.ShouldThrowUserNotFoundExceptionAsync(_request, CancellationToken);
	}

	[Fact]
	public async Task Consume_ShouldThrowUserEmailAlreadyExistsException_WhenUserEmailAlreadyExists()
	{
		// Arrange
		var email = ParticipantOnes.FirstNot(ParticipantOne).Email;
		var request = _requestBuilder.WithEmail(email).Build();

		// Assert
		await _handler.ShouldThrowUserEmailAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldThrowUserEmailAlreadyExistsException_WhenUserEmailAlreadyExistsAndEmailIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var email = ParticipantOnes.FirstNot(ParticipantOne).Email;
		var request = _requestBuilder.WithEmail(email, transformer).Build();

		// Assert
		await _handler.ShouldThrowUserEmailAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Fact]
	public async Task Consume_ShouldThrowUserNameAlreadyExistsException_WhenUserNameAlreadyExists()
	{
		// Arrange
		var name = ParticipantOnes.FirstNot(ParticipantOne).Name;
		var request = _requestBuilder.WithName(name).Build();

		// Assert
		await _handler.ShouldThrowUserNameAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldThrowUserNameAlreadyExistsException_WhenUserNameAlreadyExistsAndNameIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var name = ParticipantOnes.FirstNot(ParticipantOne).Name;
		var request = _requestBuilder.WithName(name, transformer).Build();

		// Assert
		await _handler.ShouldThrowUserNameAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Fact]
	public async Task Consume_ShouldUpdateUser_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		user.ShouldSatisfy(_request);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task Consume_ShouldUpdateUser_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldUpdateUser_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Fact]
	public async Task Consume_ShouldUpdateUser_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(ParticipantOne.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldUpdateUser_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(ParticipantOne.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldUpdateUser_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Fact]
	public async Task Consume_ShouldUpdateUser_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(ParticipantOne.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldUpdateUser_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(ParticipantOne.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task Consume_ShouldUpdateUser_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUser_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOne, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUser_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOne, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUser_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOne, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUser_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(ParticipantOne.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOne, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUser_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(ParticipantOne.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOne, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUser_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOne, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUser_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(ParticipantOne.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOne, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUser_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(ParticipantOne.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOne, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task Consume_ShouldDeleteCachedUser_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOne, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserChats_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatIds, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserChats_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatIds, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserChats_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatIds, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserChats_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(ParticipantOne.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatIds, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserChats_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(ParticipantOne.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatIds, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserChats_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatIds, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserChats_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(ParticipantOne.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatIds, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserChats_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(ParticipantOne.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatIds, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task Consume_ShouldDeleteCachedUserChats_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatIds, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserChatsChatMessages_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatsChatMessageIds, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserChatsChatMessages_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatsChatMessageIds, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserChatsChatMessages_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatsChatMessageIds, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserChatsChatMessages_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(ParticipantOne.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatsChatMessageIds, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserChatsChatMessages_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(ParticipantOne.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatsChatMessageIds, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserChatsChatMessages_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatsChatMessageIds, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserChatsChatMessages_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(ParticipantOne.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatsChatMessageIds, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserChatsChatMessages_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(ParticipantOne.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatsChatMessageIds, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task Consume_ShouldDeleteCachedUserChatsChatMessages_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatsChatMessageIds, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}
}
