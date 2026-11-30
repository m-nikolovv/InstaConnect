using InstaConnect.Common.Infrastructure.Tests.Features.Utilities;
using InstaConnect.Common.Tests.Features.DataAttributes.DateTimeOffsets.Base;
using InstaConnect.Identity.Events.Features.Users;
using InstaConnect.Posts.Infrastructure.Features.Users.EventHandlers;
using InstaConnect.Posts.Infrastructure.Tests.Features.Users.Builders;
using InstaConnect.Posts.Infrastructure.Tests.Features.Users.Utilities;
using InstaConnect.Posts.Tests.Features.Users.DataAttributes.Email;
using InstaConnect.Posts.Tests.Features.Users.DataAttributes.FirstName;
using InstaConnect.Posts.Tests.Features.Users.DataAttributes.LastName;
using InstaConnect.Posts.Tests.Features.Users.DataAttributes.ProfileImage;
using InstaConnect.Posts.Tests.Features.Users.DataAttributes.UpdatedAtUtc;

namespace InstaConnect.Posts.Infrastructure.Tests.Integration.Features.Users.EventHandlers.v1;

public class UserUpdatedEventHandlerIntegrationTests : BaseUserInfrastructureEventHandlerIntegrationTest
{
	private readonly UserUpdatedEventRequestBuilderFactory _requestBuilderFactory;
	private readonly UserUpdatedEventRequestBuilder _requestBuilder;
	private readonly UserUpdatedEventRequest _request;

	private readonly UserUpdatedEventHandler _handler;

	public UserUpdatedEventHandlerIntegrationTests(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(User);
		_request = _requestBuilder.Build();

		_handler = ServiceScope.GetUserUpdatedEventHandler();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupUpdateUserAsync(User, CancellationToken);
		await ServiceScope.SetupUpdateUserCacheAsync(
			User,
			UserPosts,
			UserPostLikes,
			UserPostComments,
			UserPostCommentLikes,
			UserPostsPostLikes,
			UserPostsPostComments,
			UserPostsPostCommentsPostCommentLikes,
			UserPostCommentsPostCommentLikes,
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
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Assert
		await _handler.ShouldThrowUserNotFoundExceptionAsync(_request, CancellationToken);
	}

	[Fact]
	public async Task Consume_ShouldThrowUserEmailAlreadyExistsException_WhenUserEmailAlreadyExists()
	{
		// Arrange
		var newUser = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(newUser, CancellationToken);
		var request = _requestBuilder.WithEmail(newUser.Email).Build();

		// Assert
		await _handler.ShouldThrowUserEmailAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldThrowUserEmailAlreadyExistsException_WhenUserEmailAlreadyExistsAndEmailIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var newUser = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(newUser, CancellationToken);
		var request = _requestBuilder.WithEmail(newUser.Email, transformer).Build();

		// Assert
		await _handler.ShouldThrowUserEmailAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Fact]
	public async Task Consume_ShouldThrowUserNameAlreadyExistsException_WhenUserNameAlreadyExists()
	{
		// Arrange
		var newUser = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(newUser, CancellationToken);
		var request = _requestBuilder.WithName(newUser.Name).Build();

		// Assert
		await _handler.ShouldThrowUserNameAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldThrowUserNameAlreadyExistsException_WhenUserNameAlreadyExistsAndNameIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var newUser = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(newUser, CancellationToken);
		var request = _requestBuilder.WithName(newUser.Name, transformer).Build();

		// Assert
		await _handler.ShouldThrowUserNameAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Fact]
	public async Task Consume_ShouldUpdateUser_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(UserId, CancellationToken);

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
		var user = await ServiceScope.GetByIdAsync(UserId, CancellationToken);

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
		var user = await ServiceScope.GetByIdAsync(UserId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Fact]
	public async Task Consume_ShouldUpdateUser_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(UserId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldUpdateUser_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(UserId, CancellationToken);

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
		var user = await ServiceScope.GetByIdAsync(UserId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Fact]
	public async Task Consume_ShouldUpdateUser_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(UserId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldUpdateUser_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(UserId, CancellationToken);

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
		var user = await ServiceScope.GetByIdAsync(UserId, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUser_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(User, CancellationToken);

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
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(User, CancellationToken);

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
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(User, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUser_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(User, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUser_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(User, CancellationToken);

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
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(User, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUser_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(User, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUser_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(User, CancellationToken);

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
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(User, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPosts_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(User, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPosts_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(User, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPosts_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(User, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPosts_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(User, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPosts_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(User, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPosts_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(User, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPosts_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(User, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPosts_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(User, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task Consume_ShouldDeleteCachedUserPosts_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(User, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostLikes_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostLikes_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostLikes_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostLikes_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostLikes_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostLikes_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostLikes_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task Consume_ShouldDeleteCachedUserPostLikes_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostComments_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostComments_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostComments_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostComments_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostComments_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostComments_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostComments_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostComments_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task Consume_ShouldDeleteCachedUserPostComments_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostCommentLikes_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostCommentLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostCommentLikes_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostCommentLikes_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostCommentLikes_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostCommentLikes_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostCommentLikes_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostCommentLikes_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task Consume_ShouldDeleteCachedUserPostCommentLikes_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostsPostLikes_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostLikes_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostsPostLikes_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostLikes_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostLikes_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostsPostLikes_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostLikes_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostLikes_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(User, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostsPostComments_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostComments_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostComments_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostsPostComments_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostComments_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostComments_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostsPostComments_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostComments_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostComments_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(User, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task Consume_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task Consume_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task Consume_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task Consume_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		await _handler.Consume(request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(User, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}
}
