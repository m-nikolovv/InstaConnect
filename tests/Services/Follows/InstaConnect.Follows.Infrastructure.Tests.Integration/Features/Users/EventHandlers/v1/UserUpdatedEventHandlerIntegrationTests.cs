using InstaConnect.Common.Infrastructure.Tests.Features.Utilities;
using InstaConnect.Common.Tests.Features.DataAttributes.DateTimeOffsets.Base;
using InstaConnect.Follows.Infrastructure.Features.Users.EventHandlers;
using InstaConnect.Follows.Infrastructure.Tests.Features.Users.Builders;
using InstaConnect.Follows.Infrastructure.Tests.Features.Users.Utilities;
using InstaConnect.Follows.Tests.Features.Users.DataAttributes.Email;
using InstaConnect.Follows.Tests.Features.Users.DataAttributes.FirstName;
using InstaConnect.Follows.Tests.Features.Users.DataAttributes.LastName;
using InstaConnect.Follows.Tests.Features.Users.DataAttributes.ProfileImage;
using InstaConnect.Follows.Tests.Features.Users.DataAttributes.UpdatedAtUtc;
using InstaConnect.Identity.Events.Features.Users;

namespace InstaConnect.Follows.Infrastructure.Tests.Integration.Features.Users.EventHandlers.v1;

public class UserUpdatedEventHandlerIntegrationTests : BaseUserInfrastructureEventHandlerIntegrationTest
{
	private readonly UserUpdatedEventRequestBuilderFactory _requestBuilderFactory;
	private readonly UserUpdatedEventRequestBuilder _requestBuilder;
	private readonly UserUpdatedEventRequest _request;

	private readonly UserUpdatedEventHandler _handler;

	public UserUpdatedEventHandlerIntegrationTests(FollowsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(Follower);
		_request = _requestBuilder.Build();

		_handler = ServiceScope.GetUserUpdatedEventHandler();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupUpdateUserAsync(Followers, CancellationToken);
		await ServiceScope.SetupUpdateUserCacheAsync(
			Follower,
			Follows,
			CancellationToken);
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
		await ServiceScope.DeleteAsync(Follower, CancellationToken);

		// Assert
		await _handler.ShouldThrowUserNotFoundExceptionAsync(_request, CancellationToken);
	}

	[Fact]
	public async Task Consume_ShouldThrowUserEmailAlreadyExistsException_WhenUserEmailAlreadyExists()
	{
		// Arrange
		var email = Followers.FirstNot(Follower).Email;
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
		var email = Followers.FirstNot(Follower).Email;
		var request = _requestBuilder.WithEmail(email, transformer).Build();

		// Assert
		await _handler.ShouldThrowUserEmailAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Fact]
	public async Task Consume_ShouldThrowUserNameAlreadyExistsException_WhenUserNameAlreadyExists()
	{
		// Arrange
		var name = Followers.FirstNot(Follower).Name;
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
		var name = Followers.FirstNot(Follower).Name;
		var request = _requestBuilder.WithName(name, transformer).Build();

		// Assert
		await _handler.ShouldThrowUserNameAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Fact]
	public async Task Consume_ShouldUpdateUser_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(FollowerId, CancellationToken);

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
		var user = await ServiceScope.GetByIdAsync(FollowerId, CancellationToken);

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
		var user = await ServiceScope.GetByIdAsync(FollowerId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Fact]
	public async Task Consume_ShouldUpdateUser_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(Follower.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(FollowerId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldUpdateUser_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(Follower.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(FollowerId, CancellationToken);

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
		var user = await ServiceScope.GetByIdAsync(FollowerId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Fact]
	public async Task Consume_ShouldUpdateUser_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(Follower.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(FollowerId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldUpdateUser_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(Follower.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(FollowerId, CancellationToken);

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
		var user = await ServiceScope.GetByIdAsync(FollowerId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUser_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(Follower, CancellationToken);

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
		var cachedUser = await ServiceScope.GetCacheByIdAsync(Follower, CancellationToken);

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
		var cachedUser = await ServiceScope.GetCacheByIdAsync(Follower, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUser_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(Follower.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(Follower, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUser_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(Follower.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(Follower, CancellationToken);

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
		var cachedUser = await ServiceScope.GetCacheByIdAsync(Follower, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUser_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(Follower.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(Follower, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUser_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(Follower.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(Follower, CancellationToken);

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
		var cachedUser = await ServiceScope.GetCacheByIdAsync(Follower, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowers_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowerIds, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowers_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowerIds, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowers_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowerIds, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowers_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(Follower.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowerIds, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowers_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(Follower.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowerIds, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowers_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowerIds, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowers_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(Follower.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowerIds, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowers_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(Follower.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowerIds, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowers_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowerIds, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowings_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowingIds, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowings_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowingIds, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowings_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowingIds, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowings_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(Follower.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowingIds, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowings_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(Follower.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowingIds, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowings_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowingIds, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowings_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(Follower.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowingIds, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowings_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(Follower.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowingIds, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task Consume_ShouldDeleteCachedUserFollowFollowings_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(Follower, FollowerFollowFollowingIds, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}
}
