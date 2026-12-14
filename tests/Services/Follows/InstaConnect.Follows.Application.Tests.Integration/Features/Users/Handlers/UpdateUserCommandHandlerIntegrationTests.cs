using InstaConnect.Common.Tests.Features.DataAttributes.DateTimeOffsets.Base;
using InstaConnect.Follows.Application.Features.Users.Commands.Update;
using InstaConnect.Follows.Application.Tests.Features.Users.Builders;
using InstaConnect.Follows.Application.Tests.Integration.Features.Users.Utilities;
using InstaConnect.Follows.Tests.Features.Users.DataAttributes.Email;
using InstaConnect.Follows.Tests.Features.Users.DataAttributes.FirstName;
using InstaConnect.Follows.Tests.Features.Users.DataAttributes.LastName;
using InstaConnect.Follows.Tests.Features.Users.DataAttributes.Name;
using InstaConnect.Follows.Tests.Features.Users.DataAttributes.ProfileImage;
using InstaConnect.Follows.Tests.Features.Users.DataAttributes.UpdatedAtUtc;

namespace InstaConnect.Follows.Application.Tests.Integration.Features.Users.Handlers;

public class UpdateUserCommandHandlerIntegrationTests : BaseUserApplicationCommandIntegrationTest
{
	private readonly UpdateUserCommandRequestBuilderFactory _requestBuilderFactory;
	private readonly UpdateUserCommandRequestBuilder _requestBuilder;
	private readonly UpdateUserCommandRequest _request;

	public UpdateUserCommandHandlerIntegrationTests(FollowsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(Follower);
		_request = _requestBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupUpdateUserAsync(Followers, CancellationToken);
		await ServiceScope.SetupUpdateUserCacheAsync(
			Follower,
			Follows,
			FollowerId,
			CancellationToken);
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
		await ServiceScope.DeleteAsync(Follower, CancellationToken);

		// Assert
		await Sender.ShouldThrowUserNotFoundExceptionAsync(_request, CancellationToken);
	}

	[Fact]
	public async Task SendAsync_ShouldThrowUserEmailAlreadyExistsException_WhenUserEmailAlreadyExists()
	{
		// Arrange
		var email = Followers.FirstNot(Follower).Email;
		var request = _requestBuilder.WithEmail(email).Build();

		// Assert
		await Sender.ShouldThrowUserEmailAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldThrowUserEmailAlreadyExistsException_WhenUserEmailAlreadyExistsAndEmailIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var email = Followers.FirstNot(Follower).Email;
		var request = _requestBuilder.WithEmail(email, transformer).Build();

		// Assert
		await Sender.ShouldThrowUserEmailAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Fact]
	public async Task SendAsync_ShouldThrowUserNameAlreadyExistsException_WhenUserNameAlreadyExists()
	{
		// Arrange
		var name = Followers.FirstNot(Follower).Name;
		var request = _requestBuilder.WithName(name).Build();

		// Assert
		await Sender.ShouldThrowUserNameAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldThrowUserNameAlreadyExistsException_WhenUserNameAlreadyExistsAndNameIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var name = Followers.FirstNot(Follower).Name;
		var request = _requestBuilder.WithName(name, transformer).Build();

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
		var request = _requestBuilder.WithName(Follower.Name).Build();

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
		var request = _requestBuilder.WithName(Follower.Name, transformer).Build();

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
		var request = _requestBuilder.WithEmail(Follower.Email).Build();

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
		var request = _requestBuilder.WithEmail(Follower.Email, transformer).Build();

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
		var request = _requestBuilder.WithName(Follower.Name).Build();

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
		var request = _requestBuilder.WithName(Follower.Name, transformer).Build();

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
		var request = _requestBuilder.WithEmail(Follower.Email).Build();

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
		var request = _requestBuilder.WithEmail(Follower.Email, transformer).Build();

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
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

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

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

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

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUser_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(Follower.Name).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUser_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(Follower.Name, transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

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

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUser_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(Follower.Email).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUser_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(Follower.Email, transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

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

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowers_WhenRequestIsValid()
	{
		// Act
		await Sender.SendAsync(_request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowers_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowers_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowers_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(Follower.Name).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowers_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(Follower.Name, transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowers_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowers_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(Follower.Email).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowers_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(Follower.Email, transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowers_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowings_WhenRequestIsValid()
	{
		// Act
		await Sender.SendAsync(_request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowings_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowings_WhenRequestAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowings_WhenNameHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithName(Follower.Name).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowings_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithName(Follower.Name, transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowings_WhenRequestAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Fact]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowings_WhenEmailHasNotChanged()
	{
		// Arrange
		var request = _requestBuilder.WithEmail(Follower.Email).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowings_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithEmail(Follower.Email, transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task SendAsync_ShouldDeleteCachedUserFollowFollowings_WhenRequestAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithProfileImage(transformer).Build();

		// Act
		await Sender.SendAsync(request, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}
}
