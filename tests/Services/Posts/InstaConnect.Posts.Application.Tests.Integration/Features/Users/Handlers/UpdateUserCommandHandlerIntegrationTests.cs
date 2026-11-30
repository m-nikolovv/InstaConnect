using InstaConnect.Common.Tests.Features.DataAttributes.DateTimeOffsets.Base;
using InstaConnect.Posts.Application.Features.Users.Commands.Update;
using InstaConnect.Posts.Application.Tests.Features.Users.Builders;
using InstaConnect.Posts.Application.Tests.Integration.Features.Users.Utilities;
using InstaConnect.Posts.Domain.Features.Users.Models.Entities;
using InstaConnect.Posts.Tests.Features.Users.DataAttributes.Email;
using InstaConnect.Posts.Tests.Features.Users.DataAttributes.FirstName;
using InstaConnect.Posts.Tests.Features.Users.DataAttributes.LastName;
using InstaConnect.Posts.Tests.Features.Users.DataAttributes.ProfileImage;
using InstaConnect.Posts.Tests.Features.Users.DataAttributes.UpdatedAtUtc;

namespace InstaConnect.Posts.Application.Tests.Integration.Features.Users.Handlers;

public class UpdateUserCommandHandlerIntegrationTests : BaseUserApplicationCommandIntegrationTest
{
	private readonly UpdateUserCommandRequestBuilderFactory _requestBuilderFactory;
	private readonly UpdateUserCommandRequestBuilder _requestBuilder;
	private readonly UpdateUserCommandRequest _request;

	public UpdateUserCommandHandlerIntegrationTests(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(User);
		_request = _requestBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupUpdateAsync(_request, User, CancellationToken);
		await ServiceScope.SetupUpdateCacheAsync(
			_request,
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
	public async Task SendAsync_ShouldThrowValidationException_WhenIdIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Assert
		await Sender.ShouldThrowInvalidValidationExceptionForIdAsync(
			request, messageTransformer, CancellationToken);
	}

	[Theory]
	[UserNameNullWithMessageData]
	[UserNameEmptyWithMessageData]
	[UserNameTooShortWithMessageData]
	[UserNameTooLongWithMessageData]
	public async Task SendAsync_ShouldThrowValidationException_WhenNameIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Assert
		await Sender.ShouldThrowInvalidValidationExceptionForNameAsync(
			request, messageTransformer, CancellationToken);
	}

	[Theory]
	[UserFirstNameNullWithMessageData]
	[UserFirstNameEmptyWithMessageData]
	[UserFirstNameTooShortWithMessageData]
	[UserFirstNameTooLongWithMessageData]
	public async Task SendAsync_ShouldThrowValidationException_WhenFirstNameIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithFirstName(transformer).Build();

		// Assert
		await Sender.ShouldThrowInvalidValidationExceptionForFirstNameAsync(
			request, messageTransformer, CancellationToken);
	}

	[Theory]
	[UserLastNameNullWithMessageData]
	[UserLastNameEmptyWithMessageData]
	[UserLastNameTooShortWithMessageData]
	[UserLastNameTooLongWithMessageData]
	public async Task SendAsync_ShouldThrowValidationException_WhenLastNameIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithLastName(transformer).Build();

		// Assert
		await Sender.ShouldThrowInvalidValidationExceptionForLastNameAsync(
			request, messageTransformer, CancellationToken);
	}

	[Theory]
	[UserEmailNullWithMessageData]
	[UserEmailEmptyWithMessageData]
	[UserEmailTooShortWithMessageData]
	[UserEmailTooLongWithMessageData]
	[UserEmailInvalidWithMessageData]
	public async Task SendAsync_ShouldThrowValidationException_WhenEmailIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Assert
		await Sender.ShouldThrowInvalidValidationExceptionForEmailAsync(
			request, messageTransformer, CancellationToken);
	}

	[Theory]
	[UserProfileImageTooLongWithMessageData]
	public async Task SendAsync_ShouldThrowValidationException_WhenProfileImageIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Assert
		await Sender.ShouldThrowInvalidValidationExceptionForProfileImageAsync(
			request, messageTransformer, CancellationToken);
	}

	[Theory]
	[UserUpdatedAtUtcEmptyWithMessageData]
	public async Task SendAsync_ShouldThrowValidationException_WhenUpdatedAtUtcIsInvalid(
		IDateTimeOffsetTransformer transformer, IDateTimeOffsetMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithUpdatedAtUtc(transformer).Build();

		// Assert
		await Sender.ShouldThrowInvalidValidationExceptionForUpdatedAtUtcAsync(
			request, messageTransformer, CancellationToken);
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
	public async Task SendAsync_ShouldThrowUserEmailAlreadyExistsException_WhenUserEmailAlreadyExists()
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);

		var request = _requestBuilder.WithEmail(user.Email).Build();

		// Assert
		await Sender.ShouldThrowUserEmailAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldThrowUserEmailAlreadyExistsException_WhenUserEmailAlreadyExistsAndEmailIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);

		var request = _requestBuilder.WithEmail(user.Email, transformer).Build();

		// Assert
		await Sender.ShouldThrowUserEmailAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Fact]
	public async Task SendAsync_ShouldThrowUserNameAlreadyExistsException_WhenUserNameAlreadyExists()
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);

		var request = _requestBuilder.WithName(user.Name).Build();

		// Assert
		await Sender.ShouldThrowUserNameAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldThrowUserNameAlreadyExistsException_WhenUserNameAlreadyExistsAndNameIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);

		var request = _requestBuilder.WithName(user.Name, transformer).Build();

		// Assert
		await Sender.ShouldThrowUserNameAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Fact]
	public async Task SendAsync_ShouldReturnResponse_WhenRequestIsValid()
	{
		// Act
		var response = await Sender.SendAsync(_request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, user);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldReturnResponse_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, user);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldReturnResponse_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, user);
	}

	[Fact]
	public async Task SendAsync_ShouldReturnResponse_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, user);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldReturnResponse_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, user);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldReturnResponse_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, user);
	}

	[Fact]
	public async Task SendAsync_ShouldReturnResponse_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, user);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldReturnResponse_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, user);
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task SendAsync_ShouldReturnResponse_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, user);
	}

	[Fact]
	public async Task SendAsync_ShouldUpdateUser_WhenRequestIsValid()
	{
		// Act
		var response = await Sender.SendAsync(_request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(_request);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldUpdateUser_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldUpdateUser_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Fact]
	public async Task SendAsync_ShouldUpdateUser_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldUpdateUser_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldUpdateUser_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Fact]
	public async Task SendAsync_ShouldUpdateUser_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldUpdateUser_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task SendAsync_ShouldUpdateUser_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		var response = await Sender.SendAsync(request, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(request);
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUser_WhenRequestIsValid()
	{
		// Act
		await Sender.SendAsync(_request, CancellationToken);
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(_request, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUser_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();
		await ServiceScope.AddUserCacheAsync(request, User, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(request, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUser_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();
		await ServiceScope.AddUserCacheAsync(request, User, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(request, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUser_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();
		await ServiceScope.AddUserCacheAsync(request, User, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(request, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUser_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();
		await ServiceScope.AddUserCacheAsync(request, User, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(request, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUser_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();
		await ServiceScope.AddUserCacheAsync(request, User, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(request, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUser_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();
		await ServiceScope.AddUserCacheAsync(request, User, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(request, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUser_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();
		await ServiceScope.AddUserCacheAsync(request, User, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(request, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task SendAsync_ShouldDeleteCachedUser_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();
		await ServiceScope.AddUserCacheAsync(request, User, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUser = await ServiceScope.GetUserCacheByIdAsync(request, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPosts_WhenRequestIsValid()
	{
		// Act
		await Sender.SendAsync(_request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(_request, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPosts_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();
		await ServiceScope.AddPostCacheRangeAsync(request, UserPosts, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(request, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPosts_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();
		await ServiceScope.AddPostCacheRangeAsync(request, UserPosts, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(request, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPosts_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();
		await ServiceScope.AddPostCacheRangeAsync(request, UserPosts, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(request, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPosts_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();
		await ServiceScope.AddPostCacheRangeAsync(request, UserPosts, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(request, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPosts_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();
		await ServiceScope.AddPostCacheRangeAsync(request, UserPosts, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(request, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPosts_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();
		await ServiceScope.AddPostCacheRangeAsync(request, UserPosts, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(request, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPosts_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();
		await ServiceScope.AddPostCacheRangeAsync(request, UserPosts, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(request, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task SendAsync_ShouldDeleteCachedUserPosts_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();
		await ServiceScope.AddPostCacheRangeAsync(request, UserPosts, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPosts = await ServiceScope.GetPostCacheByIdRangeAsync(request, UserPostIds, CancellationToken);

		// Assert
		cachedUserPosts.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostLikes_WhenRequestIsValid()
	{
		// Act
		await Sender.SendAsync(_request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(_request, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(request, UserPostLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(request, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostLikes_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(request, UserPostLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(request, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostLikes_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(request, UserPostLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(request, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostLikes_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(request, UserPostLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(request, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostLikes_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(request, UserPostLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(request, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostLikes_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(request, UserPostLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(request, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostLikes_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(request, UserPostLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(request, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task SendAsync_ShouldDeleteCachedUserPostLikes_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(request, UserPostLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(request, UserPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostComments_WhenRequestIsValid()
	{
		// Act
		await Sender.SendAsync(_request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(_request, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostComments_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(request, UserPostComments, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(request, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostComments_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(request, UserPostComments, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(request, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostComments_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(request, UserPostComments, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(request, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostComments_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(request, UserPostComments, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(request, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostComments_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(request, UserPostComments, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(request, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostComments_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(request, UserPostComments, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(request, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostComments_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(request, UserPostComments, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(request, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task SendAsync_ShouldDeleteCachedUserPostComments_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(request, UserPostComments, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(request, UserPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentLikes_WhenRequestIsValid()
	{
		// Act
		await Sender.SendAsync(_request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(_request, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentLikes_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentLikes_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentLikes_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentLikes_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentLikes_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentLikes_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentLikes_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostLikes_WhenRequestIsValid()
	{
		// Act
		await Sender.SendAsync(_request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(_request, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(request, UserPostsPostLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(request, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostLikes_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(request, UserPostsPostLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(request, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostLikes_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(request, UserPostsPostLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(request, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostLikes_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(request, UserPostsPostLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(request, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostLikes_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(request, UserPostsPostLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(request, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostLikes_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(request, UserPostsPostLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(request, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostLikes_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(request, UserPostsPostLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(request, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostLikes_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(request, UserPostsPostLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostLikes = await ServiceScope.GetPostLikeCacheByIdRangeAsync(request, UserPostsPostLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostComments_WhenRequestIsValid()
	{
		// Act
		await Sender.SendAsync(_request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(_request, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostComments_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(request, UserPostsPostComments, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(request, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostComments_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(request, UserPostsPostComments, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(request, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostComments_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(request, UserPostsPostComments, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(request, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostComments_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(request, UserPostsPostComments, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(request, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostComments_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(request, UserPostsPostComments, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(request, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostComments_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(request, UserPostsPostComments, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(request, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostComments_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(request, UserPostsPostComments, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(request, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostComments_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(request, UserPostsPostComments, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostComments = await ServiceScope.GetPostCommentCacheByIdRangeAsync(request, UserPostsPostCommentIds, CancellationToken);

		// Assert
		cachedUserPostsPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenRequestIsValid()
	{
		// Act
		await Sender.SendAsync(_request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(_request, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostsPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostsPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostsPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostsPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostsPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostsPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostsPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task SendAsync_ShouldDeleteCachedUserPostsPostCommentsPostCommentLikes_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostsPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostsPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostsPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostsPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenRequestIsValid()
	{
		// Act
		await Sender.SendAsync(_request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(_request, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(User.Name, transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(User.Email, transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task SendAsync_ShouldDeleteCachedUserPostCommentsPostCommentLikes_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(request, UserPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserPostCommentsPostCommentLikes = await ServiceScope.GetPostCommentLikeCacheByIdRangeAsync(request, UserPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedUserPostCommentsPostCommentLikes.ShouldBeEmpty();
	}
}
