using InstaConnect.Common.Tests.Features.DataAttributes.FormFileCollections.Base;
using InstaConnect.Posts.Tests.Features.PostComments.DataAttributes.Content;
using InstaConnect.Posts.Tests.Features.PostComments.DataAttributes.Images;

namespace InstaConnect.Posts.Presentation.Tests.Integration.Features.PostComments.Controllers;

public class AddPostCommentControllerIntegrationTests : BasePostCommentPresentationCommandIntegrationTest
{
	private readonly AddPostCommentApiRequestBuilderFactory _requestBuilderFactory;
	private readonly AddPostCommentApiRequestBuilder _requestBuilder;
	private readonly AddPostCommentApiRequest _request;

	public AddPostCommentControllerIntegrationTests(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(Post, User);
		_request = _requestBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupAddPostCommentAsync(
			User,
			Post,
			CancellationToken);
		await ServiceScope.SetupAddPostCommentCacheAsync(
			Post,
			PostLikes,
			PostComments,
			PostCommentLikes,
			UserId,
			CancellationToken);
		await base.InitializeAsync();
	}

	[Theory]
	[PostIdNullWithMessageData]
	[PostIdEmptyWithMessageData]
	[PostIdTooShortWithMessageData]
	[PostIdTooLongWithMessageData]
	public async Task AddAsync_ShouldThrowValidationException_WhenIdIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Assert
		await Controller.ShouldThrowInvalidValidationExceptionForIdAsync(
			request, messageTransformer, CancellationToken);
	}

	[Theory]
	[UserIdNullWithMessageData]
	[UserIdEmptyWithMessageData]
	[UserIdTooShortWithMessageData]
	[UserIdTooLongWithMessageData]
	public async Task AddAsync_ShouldThrowValidationException_WhenUserIdIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();

		// Assert
		await Controller.ShouldThrowInvalidValidationExceptionForUserIdAsync(
			request, messageTransformer, CancellationToken);
	}

	[Theory]
	[PostCommentContentNullWithMessageData]
	[PostCommentContentEmptyWithMessageData]
	[PostCommentContentTooShortWithMessageData]
	[PostCommentContentTooLongWithMessageData]
	public async Task AddAsync_ShouldThrowValidationException_WhenContentIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithContent(transformer).Build();

		// Assert
		await Controller.ShouldThrowInvalidValidationExceptionForContentAsync(
			request, messageTransformer, CancellationToken);
	}

	[Theory]
	[PostCommentImagesTooManyWithMessageData]
	[PostCommentImagesTooLargeWithMessageData]
	[PostCommentImagesInvalidContentTypeWithMessageData]
	public async Task AddAsync_ShouldThrowValidationException_WhenImagesAreInvalid(
		IFormFileCollectionTransformer transformer, IFormFileCollectionMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Assert
		await Controller.ShouldThrowInvalidValidationExceptionForImagesAsync(
			request, messageTransformer, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldThrowPostNotFoundException_WhenPostNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(Post, CancellationToken);

		// Assert
		await Controller.ShouldThrowPostNotFoundExceptionAsync(_request, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldThrowUserNotFoundException_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Assert
		await Controller.ShouldThrowUserNotFoundExceptionAsync(_request, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldReturnCreatedStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await Controller.AddAsync(_request, CancellationToken);

		// Assert
		response.ShouldBeActionResultWithCreatedStatusCode();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldReturnCreatedStatusCode_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);

		// Assert
		response.ShouldBeActionResultWithCreatedStatusCode();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldReturnCreatedStatusCode_WhenRequestAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);

		// Assert
		response.ShouldBeActionResultWithCreatedStatusCode();
	}

	[Theory]
	[PostCommentImagesEmptyData]
	[PostCommentImagesJpegData]
	[PostCommentImagesPngData]
	[PostCommentImagesWebpData]
	[PostCommentImagesJpegDifferentCaseData]
	[PostCommentImagesPngDifferentCaseData]
	[PostCommentImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldReturnCreatedStatusCode_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);

		// Assert
		response.ShouldBeActionResultWithCreatedStatusCode();
	}

	[Fact]
	public async Task AddAsync_ShouldReturnResponse_WhenRequestIsValid()
	{
		// Act
		var response = await Controller.AddAsync(_request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, postComment);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldReturnResponse_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, postComment);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldReturnResponse_WhenRequestAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, postComment);
	}

	[Theory]
	[PostCommentImagesEmptyData]
	[PostCommentImagesJpegData]
	[PostCommentImagesPngData]
	[PostCommentImagesWebpData]
	[PostCommentImagesJpegDifferentCaseData]
	[PostCommentImagesPngDifferentCaseData]
	[PostCommentImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldReturnResponse_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, postComment);
	}

	[Fact]
	public async Task AddAsync_ShouldAddPostComment_WhenRequestIsValid()
	{
		// Act
		var response = await Controller.AddAsync(_request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postComment.ShouldSatisfy(_request);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldAddPostComment_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postComment.ShouldSatisfy(request);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldAddPostComment_WhenRequestAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postComment.ShouldSatisfy(request);
	}

	[Theory]
	[PostCommentImagesEmptyData]
	[PostCommentImagesJpegData]
	[PostCommentImagesPngData]
	[PostCommentImagesWebpData]
	[PostCommentImagesJpegDifferentCaseData]
	[PostCommentImagesPngDifferentCaseData]
	[PostCommentImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldAddPostComment_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postComment.ShouldSatisfy(request);
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedPost_WhenRequestIsValid()
	{
		// Act
		await Controller.AddAsync(_request, CancellationToken);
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
		await Controller.AddAsync(request, CancellationToken);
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

		// Act
		await Controller.AddAsync(request, CancellationToken);
		var cachedPost = await ServiceScope.GetCacheByIdAsync(PostId, UserId, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Theory]
	[PostCommentImagesEmptyData]
	[PostCommentImagesJpegData]
	[PostCommentImagesPngData]
	[PostCommentImagesWebpData]
	[PostCommentImagesJpegDifferentCaseData]
	[PostCommentImagesPngDifferentCaseData]
	[PostCommentImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPost_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		await Controller.AddAsync(request, CancellationToken);
		var cachedPost = await ServiceScope.GetCacheByIdAsync(PostId, UserId, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedPostPostLikes_WhenRequestIsValid()
	{
		// Act
		await Controller.AddAsync(_request, CancellationToken);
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
		await Controller.AddAsync(request, CancellationToken);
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

		// Act
		await Controller.AddAsync(request, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostCommentImagesEmptyData]
	[PostCommentImagesJpegData]
	[PostCommentImagesPngData]
	[PostCommentImagesWebpData]
	[PostCommentImagesJpegDifferentCaseData]
	[PostCommentImagesPngDifferentCaseData]
	[PostCommentImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostPostLikes_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		await Controller.AddAsync(request, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedPostPostComments_WhenRequestIsValid()
	{
		// Act
		await Controller.AddAsync(_request, CancellationToken);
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
		await Controller.AddAsync(request, CancellationToken);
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

		// Act
		await Controller.AddAsync(request, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentIds, UserId, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Theory]
	[PostCommentImagesEmptyData]
	[PostCommentImagesJpegData]
	[PostCommentImagesPngData]
	[PostCommentImagesWebpData]
	[PostCommentImagesJpegDifferentCaseData]
	[PostCommentImagesPngDifferentCaseData]
	[PostCommentImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostPostComments_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		await Controller.AddAsync(request, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentIds, UserId, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenRequestIsValid()
	{
		// Act
		await Controller.AddAsync(_request, CancellationToken);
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
		await Controller.AddAsync(request, CancellationToken);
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

		// Act
		await Controller.AddAsync(request, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentsPostCommentLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostCommentImagesEmptyData]
	[PostCommentImagesJpegData]
	[PostCommentImagesPngData]
	[PostCommentImagesWebpData]
	[PostCommentImagesJpegDifferentCaseData]
	[PostCommentImagesPngDifferentCaseData]
	[PostCommentImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		await Controller.AddAsync(request, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentsPostCommentLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task AddAsync_ShouldPublishPostCommentAddedEvent_WhenRequestIsValid()
	{
		// Act
		var response = await Controller.AddAsync(_request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var eventRequest = await CommentEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_request, postComment);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostCommentAddedEvent_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var eventRequest = await CommentEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, postComment);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostCommentAddedEvent_WhenRequestAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var eventRequest = await CommentEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, postComment);
	}

	[Theory]
	[PostCommentImagesEmptyData]
	[PostCommentImagesJpegData]
	[PostCommentImagesPngData]
	[PostCommentImagesWebpData]
	[PostCommentImagesJpegDifferentCaseData]
	[PostCommentImagesPngDifferentCaseData]
	[PostCommentImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostCommentAddedEvent_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var eventRequest = await CommentEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, postComment);
	}

	[Fact]
	public async Task AddAsync_ShouldPublishPostCommentAddedNotification_WhenRequestIsValid()
	{
		// Act
		var response = await Controller.AddAsync(_request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var notificationRequest = await CommentNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_request, postComment);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostCommentAddedNotification_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var notificationRequest = await CommentNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, postComment);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostCommentAddedNotification_WhenRequestAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var notificationRequest = await CommentNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, postComment);
	}

	[Theory]
	[PostCommentImagesEmptyData]
	[PostCommentImagesJpegData]
	[PostCommentImagesPngData]
	[PostCommentImagesWebpData]
	[PostCommentImagesJpegDifferentCaseData]
	[PostCommentImagesPngDifferentCaseData]
	[PostCommentImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostCommentAddedNotification_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var notificationRequest = await CommentNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, postComment);
	}

	[Fact]
	public async Task AddAsync_ShouldAddPostCommentImages_WhenRequestIsValid()
	{
		// Act
		var response = await Controller.AddAsync(_request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postComment.PostCommentImages.ShouldSatisfy(_request);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldAddPostCommentImages_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postComment.PostCommentImages.ShouldSatisfy(request);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldAddPostCommentImages_WhenRequestAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithUserId(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postComment.PostCommentImages.ShouldSatisfy(request);
	}

	[Theory]
	[PostCommentImagesEmptyData]
	[PostCommentImagesJpegData]
	[PostCommentImagesPngData]
	[PostCommentImagesWebpData]
	[PostCommentImagesJpegDifferentCaseData]
	[PostCommentImagesPngDifferentCaseData]
	[PostCommentImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldAddPostCommentImages_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postComment.PostCommentImages.ShouldSatisfy(request);
	}
}
