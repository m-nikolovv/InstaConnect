using System.Security.Claims;

using InstaConnect.Posts.Tests.Features.Posts.DataAttributes.Content;
using InstaConnect.Posts.Tests.Features.Posts.DataAttributes.Title;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.Users.Builders;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.Posts.Endpoints;

public class UpdatePostFunctionalTests : BasePostPresentationCommandFunctionalTest
{
	private readonly UpdatePostApiRequestBuilderFactory _requestBuilderFactory;
	private readonly UpdatePostApiRequestBuilder _requestBuilder;
	private readonly UpdatePostApiRequest _request;

	private readonly ClaimsBuilderFactory _claimsBuilderFactory;
	private readonly ClaimsBuilder _claimsBuilder;
	private readonly ICollection<Claim> _claims;

	public UpdatePostFunctionalTests(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(Post);
		_request = _requestBuilder.Build();

		_claimsBuilderFactory = new();
		_claimsBuilder = _claimsBuilderFactory.Create(User);
		_claims = _claimsBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupUpdatePostAsync(
			User,
			Post,
			PostImages,
			CancellationToken);
		await ServiceScope.SetupUpdatePostCacheAsync(
			Post,
			PostLikes,
			PostComments,
			PostCommentLikes,
			UserId,
			CancellationToken);
		await base.InitializeAsync();
	}

	[Fact]
	public async Task UpdateAsync_ShouldReturnUnauthorizedStatusCode_WhenRequestIsUnauthorized()
	{
		// Act
		var response = await ApiClient.UpdateStatusCodeAsync(_request, CancellationToken);

		// Assert
		response.ShouldBeUnauthorized();
	}

	[Fact]
	public async Task UpdateAsync_ShouldHaveForbiddenStatusCode_WhenUserIsNotOwner()
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var claims = _claimsBuilderFactory.Create(user).Build();

		// Act
		var response = await ApiClient.UpdateStatusCodeAsync(_request, claims, CancellationToken);

		// Assert
		response.ShouldBeForbidden();
	}

	[Theory]
	[PostIdTooShortData]
	[PostIdTooLongData]
	public async Task UpdateAsync_ShouldHaveBadRequestStatusCode_WhenIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.UpdateStatusCodeAsync(request, _claims, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[PostIdTooShortWithMessageData]
	[PostIdTooLongWithMessageData]
	public async Task UpdateAsync_ShouldHaveBadRequestProblemDetails_WhenIdIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.UpdateProblemDetailsAsync(request, _claims, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForId(request, messageTransformer);
	}

	[Theory]
	[PostTitleNullData]
	[PostTitleEmptyData]
	[PostTitleTooShortData]
	[PostTitleTooLongData]
	public async Task UpdateAsync_ShouldHaveBadRequestStatusCode_WhenTitleIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithTitle(transformer).Build();

		// Act
		var response = await ApiClient.UpdateStatusCodeAsync(request, _claims, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[PostTitleNullWithMessageData]
	[PostTitleEmptyWithMessageData]
	[PostTitleTooShortWithMessageData]
	[PostTitleTooLongWithMessageData]
	public async Task UpdateAsync_ShouldHaveBadRequestProblemDetails_WhenTitleIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithTitle(transformer).Build();

		// Act
		var response = await ApiClient.UpdateProblemDetailsAsync(request, _claims, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForTitle(request, messageTransformer);
	}

	[Theory]
	[PostContentNullData]
	[PostContentEmptyData]
	[PostContentTooShortData]
	[PostContentTooLongData]
	public async Task UpdateAsync_ShouldHaveBadRequestStatusCode_WhenContentIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithContent(transformer).Build();

		// Act
		var response = await ApiClient.UpdateStatusCodeAsync(request, _claims, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[PostContentNullWithMessageData]
	[PostContentEmptyWithMessageData]
	[PostContentTooShortWithMessageData]
	[PostContentTooLongWithMessageData]
	public async Task UpdateAsync_ShouldHaveBadRequestProblemDetails_WhenContentIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithContent(transformer).Build();

		// Act
		var response = await ApiClient.UpdateProblemDetailsAsync(request, _claims, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForContent(request, messageTransformer);
	}

	[Fact]
	public async Task UpdateAsync_ShouldHaveNotFoundStatusCode_WhenPostNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(Post, CancellationToken);

		// Act
		var response = await ApiClient.UpdateStatusCodeAsync(_request, _claims, CancellationToken);

		// Assert
		response.ShouldBeNotFound();
	}

	[Fact]
	public async Task UpdateAsync_ShouldHavePostNotFoundProblemDetails_WhenPostNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(Post, CancellationToken);

		// Act
		var response = await ApiClient.UpdateProblemDetailsAsync(_request, _claims, CancellationToken);

		// Assert
		response.ShouldSatisfyPostNotFound(_request);
	}

	[Fact]
	public async Task UpdateAsync_ShouldHaveOkStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await ApiClient.UpdateStatusCodeAsync(_request, _claims, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task UpdateAsync_ShouldHaveOkStatusCode_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.UpdateStatusCodeAsync(request, _claims, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Fact]
	public async Task UpdateAsync_ShouldReturnResponse_WhenRequestIsValid()
	{
		// Act
		var response = await ApiClient.UpdateAsync(_request, _claims, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, Post);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task UpdateAsync_ShouldReturnResponse_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.UpdateAsync(request, _claims, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, Post);
	}

	[Fact]
	public async Task UpdateAsync_ShouldUpdatePost_WhenRequestIsValid()
	{
		// Act
		var response = await ApiClient.UpdateAsync(_request, _claims, CancellationToken);
		var post = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		post.ShouldSatisfy(_request);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task UpdateAsync_ShouldUpdatePost_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.UpdateAsync(request, _claims, CancellationToken);
		var post = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		post.ShouldSatisfy(request);
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedPost_WhenRequestIsValid()
	{
		// Act
		await ApiClient.UpdateAsync(_request, _claims, CancellationToken);
		var cachedPost = await ServiceScope.GetCacheByIdAsync(PostId, UserId, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedPost_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await ApiClient.UpdateAsync(request, _claims, CancellationToken);
		var cachedPost = await ServiceScope.GetCacheByIdAsync(PostId, UserId, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedPostPostLikes_WhenRequestIsValid()
	{
		// Act
		await ApiClient.UpdateAsync(_request, _claims, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedPostPostLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await ApiClient.UpdateAsync(request, _claims, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedPostPostComments_WhenRequestIsValid()
	{
		// Act
		await ApiClient.UpdateAsync(_request, _claims, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentIds, UserId, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedPostPostComments_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await ApiClient.UpdateAsync(request, _claims, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentIds, UserId, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenRequestIsValid()
	{
		// Act
		await ApiClient.UpdateAsync(_request, _claims, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentsPostCommentLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await ApiClient.UpdateAsync(request, _claims, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentsPostCommentLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldPublishPostUpdatedEvent_WhenRequestIsValid()
	{
		// Act
		var response = await ApiClient.UpdateAsync(_request, _claims, CancellationToken);
		var post = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var eventRequest = await EventClient.PublishedUpdatedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_request, post);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task UpdateAsync_ShouldPublishPostUpdatedEvent_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.UpdateAsync(request, _claims, CancellationToken);
		var post = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var eventRequest = await EventClient.PublishedUpdatedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, post);
	}

	[Fact]
	public async Task UpdateAsync_ShouldPublishPostUpdatedNotification_WhenRequestIsValid()
	{
		// Act
		var response = await ApiClient.UpdateAsync(_request, _claims, CancellationToken);
		var post = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var notificationRequest = await NotificationClient.PublishedUpdatedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_request, post);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task UpdateAsync_ShouldPublishPostUpdatedNotification_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.UpdateAsync(request, _claims, CancellationToken);
		var post = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var notificationRequest = await NotificationClient.PublishedUpdatedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, post);
	}
}
