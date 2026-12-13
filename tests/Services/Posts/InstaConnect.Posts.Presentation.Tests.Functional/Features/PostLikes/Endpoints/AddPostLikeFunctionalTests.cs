using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.Users.Builders;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.PostLikes.Endpoints;

public class AddPostLikeFunctionalTests : BasePostLikePresentationCommandFunctionalTest
{
	private readonly AddPostLikeApiRequestBuilderFactory _requestBuilderFactory;
	private readonly AddPostLikeApiRequestBuilder _requestBuilder;
	private readonly AddPostLikeApiRequest _request;

	private readonly AccessTokenBuilderFactory _accessTokenBuilderFactory;
	private readonly AccessTokenBuilder _accessTokenBuilder;
	private readonly AccessToken _accessToken;

	public AddPostLikeFunctionalTests(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(Post, User);
		_request = _requestBuilder.Build();

		_accessTokenBuilderFactory = new(BaseAccessTokenGenerator);
		_accessTokenBuilder = _accessTokenBuilderFactory.Create(User);
		_accessToken = _accessTokenBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupAddPostLikeAsync(
			User,
			Post,
			CancellationToken);
		await ServiceScope.SetupAddPostLikeCacheAsync(
			Post,
			PostLikes,
			PostComments,
			PostCommentLikes,
			UserId,
			CancellationToken);
		await base.InitializeAsync();
	}

	[Fact]
	public async Task AddAsync_ShouldReturnUnauthorizedStatusCode_WhenRequestIsUnauthorized()
	{
		// Act
		var response = await LikeApiClient.AddStatusCodeAsync(_request, CancellationToken);

		// Assert
		response.ShouldBeUnauthorized();
	}

	[Theory]
	[PostIdTooShortData]
	[PostIdTooLongData]
	public async Task AddAsync_ShouldHaveBadRequestStatusCode_WhenIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[PostIdTooShortWithMessageData]
	[PostIdTooLongWithMessageData]
	public async Task AddAsync_ShouldHaveBadRequestProblemDetails_WhenIdIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForId(request, messageTransformer);
	}

	[Theory]
	[UserIdEmptyData]
	[UserIdTooShortData]
	[UserIdTooLongData]
	public async Task AddAsync_ShouldHaveBadRequestStatusCode_WhenUserIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddStatusCodeAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[UserIdEmptyWithMessageData]
	[UserIdTooShortWithMessageData]
	[UserIdTooLongWithMessageData]
	public async Task AddAsync_ShouldHaveBadRequestProblemDetails_WhenUserIdIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddProblemDetailsAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForUserId(request, messageTransformer);
	}

	[Fact]
	public async Task AddAsync_ShouldHaveNotFoundStatusCode_WhenPostNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(Post, CancellationToken);

		// Act
		var response = await LikeApiClient.AddStatusCodeAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeNotFound();
	}

	[Fact]
	public async Task AddAsync_ShouldHavePostNotFoundProblemDetails_WhenPostNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(Post, CancellationToken);

		// Act
		var response = await LikeApiClient.AddProblemDetailsAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyPostNotFound(_request);
	}

	[Fact]
	public async Task AddAsync_ShouldHaveNotFoundStatusCode_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Act
		var response = await LikeApiClient.AddStatusCodeAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeNotFound();
	}

	[Fact]
	public async Task AddAsync_ShouldHaveUserNotFoundProblemDetails_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Act
		var response = await LikeApiClient.AddProblemDetailsAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyUserNotFound(_request);
	}

	[Fact]
	public async Task AddAsync_ShouldHaveBadRequestStatusCode_WhenPostLikeAlreadyExists()
	{
		// Arrange
		await ServiceScope.AddAsync(PostLike, CancellationToken);

		// Act
		var response = await LikeApiClient.AddStatusCodeAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldHaveBadRequestStatusCode_WhenPostLikeAlreadyExistsAndIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		await ServiceScope.AddAsync(PostLike, CancellationToken);
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldHaveBadRequestStatusCode_WhenPostLikeAlreadyExistsAndUserIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		await ServiceScope.AddAsync(PostLike, CancellationToken);
		var request = _requestBuilder.WithUserId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddStatusCodeAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Fact]
	public async Task AddAsync_ShouldHavePostLikeAlreadyExistsProblemDetails_WhenPostLikeAlreadyExists()
	{
		// Arrange
		await ServiceScope.AddAsync(PostLike, CancellationToken);

		// Act
		var response = await LikeApiClient.AddProblemDetailsAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyPostLikeAlreadyExists(_request);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldHavePostLikeAlreadyExistsProblemDetails_WhenPostLikeAlreadyExistsAndIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		await ServiceScope.AddAsync(PostLike, CancellationToken);
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyPostLikeAlreadyExists(request);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldHavePostLikeAlreadyExistsProblemDetails_WhenPostLikeAlreadyExistsAndUserIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		await ServiceScope.AddAsync(PostLike, CancellationToken);
		var request = _requestBuilder.WithUserId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddProblemDetailsAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyPostLikeAlreadyExists(request);
	}

	[Fact]
	public async Task AddAsync_ShouldHaveCreatedStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await LikeApiClient.AddStatusCodeAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeCreated();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldHaveCreatedStatusCode_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeCreated();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldHaveCreatedStatusCode_WhenRequestAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddStatusCodeAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeCreated();
	}

	[Fact]
	public async Task AddAsync_ShouldReturnResponse_WhenRequestIsValid()
	{
		// Act
		var response = await LikeApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, postLike);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldReturnResponse_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddAsync(request, _accessToken, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, postLike);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldReturnResponse_WhenRequestAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddAsync(request, accessToken, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, postLike);
	}

	[Fact]
	public async Task AddAsync_ShouldAddPostLike_WhenRequestIsValid()
	{
		// Act
		var response = await LikeApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postLike.ShouldSatisfy(_request);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldAddPostLike_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddAsync(request, _accessToken, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postLike.ShouldSatisfy(request);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldAddPostLike_WhenRequestAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddAsync(request, accessToken, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postLike.ShouldSatisfy(request);
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedPost_WhenRequestIsValid()
	{
		// Act
		await LikeApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var cachedPost = await ServiceScope.GetCacheByIdAsync(PostId, UserId, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPost_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await LikeApiClient.AddAsync(request, _accessToken, CancellationToken);
		var cachedPost = await ServiceScope.GetCacheByIdAsync(PostId, UserId, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPost_WhenRequestAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		await LikeApiClient.AddAsync(request, accessToken, CancellationToken);
		var cachedPost = await ServiceScope.GetCacheByIdAsync(PostId, UserId, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedPostPostLikes_WhenRequestIsValid()
	{
		// Act
		await LikeApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostPostLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await LikeApiClient.AddAsync(request, _accessToken, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostPostLikes_WhenRequestAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		await LikeApiClient.AddAsync(request, accessToken, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedPostPostComments_WhenRequestIsValid()
	{
		// Act
		await LikeApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentIds, UserId, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostPostComments_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await LikeApiClient.AddAsync(request, _accessToken, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentIds, UserId, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostPostComments_WhenRequestAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		await LikeApiClient.AddAsync(request, accessToken, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentIds, UserId, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenRequestIsValid()
	{
		// Act
		await LikeApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentsPostCommentLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await LikeApiClient.AddAsync(request, _accessToken, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentsPostCommentLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenRequestAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		await LikeApiClient.AddAsync(request, accessToken, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentsPostCommentLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task AddAsync_ShouldPublishPostLikeAddedEvent_WhenRequestIsValid()
	{
		// Act
		var response = await LikeApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var eventRequest = await LikeEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_request, postLike);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostLikeAddedEvent_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddAsync(request, _accessToken, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var eventRequest = await LikeEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, postLike);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostLikeAddedEvent_WhenRequestAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddAsync(request, accessToken, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var eventRequest = await LikeEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, postLike);
	}

	[Fact]
	public async Task AddAsync_ShouldPublishPostLikeAddedNotification_WhenRequestIsValid()
	{
		// Act
		var response = await LikeApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var notificationRequest = await LikeNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_request, postLike);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostLikeAddedNotification_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddAsync(request, _accessToken, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var notificationRequest = await LikeNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, postLike);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostLikeAddedNotification_WhenRequestAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await LikeApiClient.AddAsync(request, accessToken, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var notificationRequest = await LikeNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, postLike);
	}
}
