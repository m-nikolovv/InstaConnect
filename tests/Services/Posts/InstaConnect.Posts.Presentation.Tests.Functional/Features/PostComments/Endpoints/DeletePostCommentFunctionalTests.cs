using System.Security.Claims;

using InstaConnect.Common.Tests.Features.DataAttributes.Claims.Base;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.Users.Builders;
using InstaConnect.Posts.Tests.Features.PostCommentImages.Utilities;
using InstaConnect.Posts.Tests.Features.Users.Builders;
using InstaConnect.Posts.Tests.Features.Users.DataAttributes.ApplicationClaim;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.PostComments.Endpoints;

public class DeletePostCommentFunctionalTests : BasePostCommentPresentationCommandFunctionalTest
{
	private readonly DeletePostCommentApiRequestBuilderFactory _requestBuilderFactory;
	private readonly DeletePostCommentApiRequestBuilder _requestBuilder;
	private readonly DeletePostCommentApiRequest _request;

	private readonly ClaimsBuilderFactory _claimsBuilderFactory;
	private readonly ClaimsBuilder _claimsBuilder;
	private readonly ICollection<Claim> _claims;

	public DeletePostCommentFunctionalTests(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(PostComment);
		_request = _requestBuilder.Build();

		_claimsBuilderFactory = new();
		_claimsBuilder = _claimsBuilderFactory.Create(User);
		_claims = _claimsBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupDeletePostCommentAsync(
			Users,
			Post,
			PostComment,
			PostCommentLikes,
			PostCommentImages,
			CancellationToken);
		await ServiceScope.SetupDeletePostCommentCacheAsync(
			Post,
			PostLikes,
			PostComments,
			PostCommentLikes,
			UserId,
			CancellationToken);
		await base.InitializeAsync();
	}

	[Fact]
	public async Task DeleteAsync_ShouldReturnUnauthorizedStatusCode_WhenRequestIsUnauthorized()
	{
		// Act
		var response = await CommentApiClient.DeleteStatusCodeAsync(_request, CancellationToken);

		// Assert
		response.ShouldBeUnauthorized();
	}

	[Fact]
	public async Task DeleteAsync_ShouldHaveForbiddenStatusCode_WhenUserIsNotOwner()
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var claims = _claimsBuilderFactory.Create(user).Build();

		// Act
		var response = await CommentApiClient.DeleteStatusCodeAsync(_request, claims, CancellationToken);

		// Assert
		response.ShouldBeForbidden();
	}

	[Theory]
	[UserApplicationClaimEmptyData]
	public async Task DeleteAsync_ShouldHaveForbiddenStatusCode_WhenApplicationClaimIsInvalid(
		IApplicationClaimTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var claims = _claimsBuilderFactory.Create(user).WithApplicationClaim(transformer).Build();

		// Act
		var response = await CommentApiClient.DeleteStatusCodeAsync(_request, claims, CancellationToken);

		// Assert
		response.ShouldBeForbidden();
	}

	[Theory]
	[PostIdTooShortData]
	[PostIdTooLongData]
	public async Task DeleteAsync_ShouldHaveBadRequestStatusCode_WhenIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await CommentApiClient.DeleteStatusCodeAsync(request, _claims, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[PostIdTooShortWithMessageData]
	[PostIdTooLongWithMessageData]
	public async Task DeleteAsync_ShouldHaveBadRequestProblemDetails_WhenIdIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await CommentApiClient.DeleteProblemDetailsAsync(request, _claims, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForId(request, messageTransformer);
	}

	[Theory]
	[PostCommentIdTooShortData]
	[PostCommentIdTooLongData]
	public async Task DeleteAsync_ShouldHaveBadRequestStatusCode_WhenCommentIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCommentId(transformer).Build();

		// Act
		var response = await CommentApiClient.DeleteStatusCodeAsync(request, _claims, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[PostCommentIdTooShortWithMessageData]
	[PostCommentIdTooLongWithMessageData]
	public async Task DeleteAsync_ShouldHaveBadRequestProblemDetails_WhenCommentIdIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithCommentId(transformer).Build();

		// Act
		var response = await CommentApiClient.DeleteProblemDetailsAsync(request, _claims, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForCommentId(request, messageTransformer);
	}

	[Fact]
	public async Task DeleteAsync_ShouldHaveNotFoundStatusCode_WhenPostNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(Post, CancellationToken);

		// Act
		var response = await CommentApiClient.DeleteStatusCodeAsync(_request, _claims, CancellationToken);

		// Assert
		response.ShouldBeNotFound();
	}

	[Fact]
	public async Task DeleteAsync_ShouldHavePostNotFoundProblemDetails_WhenPostNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(Post, CancellationToken);

		// Act
		var response = await CommentApiClient.DeleteProblemDetailsAsync(_request, _claims, CancellationToken);

		// Assert
		response.ShouldSatisfyPostNotFound(_request);
	}

	[Fact]
	public async Task DeleteAsync_ShouldHaveNotFoundStatusCode_WhenPostCommentNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(PostComment, CancellationToken);

		// Act
		var response = await CommentApiClient.DeleteStatusCodeAsync(_request, _claims, CancellationToken);

		// Assert
		response.ShouldBeNotFound();
	}

	[Fact]
	public async Task DeleteAsync_ShouldHavePostCommentNotFoundProblemDetails_WhenPostCommentNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(PostComment, CancellationToken);

		// Act
		var response = await CommentApiClient.DeleteProblemDetailsAsync(_request, _claims, CancellationToken);

		// Assert
		response.ShouldSatisfyPostCommentNotFound(_request);
	}

	[Fact]
	public async Task DeleteAsync_ShouldHaveNoContentStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await CommentApiClient.DeleteStatusCodeAsync(_request, _claims, CancellationToken);

		// Assert
		response.ShouldBeNoContent();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldHaveNoContentStatusCode_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await CommentApiClient.DeleteStatusCodeAsync(request, _claims, CancellationToken);

		// Assert
		response.ShouldBeNoContent();
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task DeleteAsync_ShouldHaveNoContentStatusCode_WhenRequestAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCommentId(transformer).Build();

		// Act
		var response = await CommentApiClient.DeleteStatusCodeAsync(request, _claims, CancellationToken);

		// Assert
		response.ShouldBeNoContent();
	}

	[Fact]
	public async Task DeleteAsync_ShouldHaveNoContentStatusCode_WhenUserOwnsPost()
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithCommentId(postComment.Id).Build();

		// Act
		var response = await CommentApiClient.DeleteStatusCodeAsync(request, _claims, CancellationToken);

		// Assert
		response.ShouldBeNoContent();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldHaveNoContentStatusCode_WhenUserOwnsPostAndIdIsValid(
		IStringTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithId(transformer).WithCommentId(postComment.Id).Build();

		// Act
		var response = await CommentApiClient.DeleteStatusCodeAsync(request, _claims, CancellationToken);

		// Assert
		response.ShouldBeNoContent();
	}

	[Theory]
	[UserApplicationClaimAdminData]
	public async Task DeleteAsync_ShouldHaveNoContentStatusCode_WhenApplicationClaimIsValid(
		IApplicationClaimTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var claims = _claimsBuilderFactory.Create(user).WithApplicationClaim(transformer).Build();

		// Act
		var response = await CommentApiClient.DeleteStatusCodeAsync(_request, claims, CancellationToken);

		// Assert
		response.ShouldBeNoContent();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeletePostComment_WhenRequestIsValid()
	{
		// Act
		await CommentApiClient.DeleteAsync(_request, _claims, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(PostCommentId, CancellationToken);

		// Assert
		postComment.ShouldBeNull();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeletePostComment_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(PostCommentId, CancellationToken);

		// Assert
		postComment.ShouldBeNull();
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeletePostComment_WhenRequestAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCommentId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(PostCommentId, CancellationToken);

		// Assert
		postComment.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeletePostComment_WhenUserOwnsPost()
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var deletedPostComment = await ServiceScope.GetByIdAsync(postComment.Id, CancellationToken);

		// Assert
		deletedPostComment.ShouldBeNull();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeletePostComment_WhenUserOwnsPostAndIdIsValid(
		IStringTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithId(transformer).WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var deletedPostComment = await ServiceScope.GetByIdAsync(postComment.Id, CancellationToken);

		// Assert
		deletedPostComment.ShouldBeNull();
	}

	[Theory]
	[UserApplicationClaimAdminData]
	public async Task DeleteAsync_ShouldDeletePostComment_WhenApplicationClaimIsValid(
		IApplicationClaimTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var claims = _claimsBuilderFactory.Create(user).WithApplicationClaim(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(_request, claims, CancellationToken);
		var postComment = await ServiceScope.GetByIdAsync(PostCommentId, CancellationToken);

		// Assert
		postComment.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPostComment_WhenRequestIsValid()
	{
		// Act
		await CommentApiClient.DeleteAsync(_request, _claims, CancellationToken);
		var cachedPostComment = await ServiceScope.GetCacheByIdAsync(PostCommentId, UserId, CancellationToken);

		// Assert
		cachedPostComment.ShouldBeNull();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPostComment_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostComment = await ServiceScope.GetCacheByIdAsync(PostCommentId, UserId, CancellationToken);

		// Assert
		cachedPostComment.ShouldBeNull();
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPostComment_WhenRequestAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCommentId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostComment = await ServiceScope.GetCacheByIdAsync(PostCommentId, UserId, CancellationToken);

		// Assert
		cachedPostComment.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPostComment_WhenUserOwnsPost()
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostComment = await ServiceScope.GetCacheByIdAsync(postComment.Id, UserId, CancellationToken);

		// Assert
		cachedPostComment.ShouldBeNull();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPostComment_WhenUserOwnsPostAndIdIsValid(
		IStringTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithId(transformer).WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostComment = await ServiceScope.GetCacheByIdAsync(postComment.Id, UserId, CancellationToken);

		// Assert
		cachedPostComment.ShouldBeNull();
	}

	[Theory]
	[UserApplicationClaimAdminData]
	public async Task DeleteAsync_ShouldDeleteCachedPostComment_WhenApplicationClaimIsValid(
		IApplicationClaimTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var claims = _claimsBuilderFactory.Create(user).WithApplicationClaim(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(_request, claims, CancellationToken);
		var cachedPostComment = await ServiceScope.GetCacheByIdAsync(PostCommentId, UserId, CancellationToken);

		// Assert
		cachedPostComment.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPostCommentPostCommentLikes_WhenRequestIsValid()
	{
		// Act
		await CommentApiClient.DeleteAsync(_request, _claims, CancellationToken);
		var cachedPostCommentPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(PostCommentPostCommentLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostCommentPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPostCommentPostCommentLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostCommentPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(PostCommentPostCommentLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostCommentPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPostCommentPostCommentLikes_WhenRequestAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCommentId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostCommentPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(PostCommentPostCommentLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostCommentPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPostCommentPostCommentLikes_WhenUserOwnsPost()
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostCommentPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync([.. postComment.PostCommentLikes.Select(p => p.Id)], UserId, CancellationToken);

		// Assert
		cachedPostCommentPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPostCommentPostCommentLikes_WhenUserOwnsPostAndIdIsValid(
		IStringTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithId(transformer).WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostCommentPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync([.. postComment.PostCommentLikes.Select(p => p.Id)], UserId, CancellationToken);

		// Assert
		cachedPostCommentPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserApplicationClaimAdminData]
	public async Task DeleteAsync_ShouldDeleteCachedPostCommentPostCommentLikes_WhenApplicationClaimIsValid(
		IApplicationClaimTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var claims = _claimsBuilderFactory.Create(user).WithApplicationClaim(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(_request, claims, CancellationToken);
		var cachedPostCommentPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(PostCommentPostCommentLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostCommentPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPost_WhenRequestIsValid()
	{
		// Act
		await CommentApiClient.DeleteAsync(_request, _claims, CancellationToken);
		var cachedPost = await ServiceScope.GetCacheByIdAsync(PostId, UserId, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPost_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPost = await ServiceScope.GetCacheByIdAsync(PostId, UserId, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPost_WhenRequestAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCommentId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPost = await ServiceScope.GetCacheByIdAsync(PostId, UserId, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPost_WhenUserOwnsPost()
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPost = await ServiceScope.GetCacheByIdAsync(PostId, UserId, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPost_WhenUserOwnsPostAndIdIsValid(
		IStringTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithId(transformer).WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPost = await ServiceScope.GetCacheByIdAsync(PostId, UserId, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Theory]
	[UserApplicationClaimAdminData]
	public async Task DeleteAsync_ShouldDeleteCachedPost_WhenApplicationClaimIsValid(
		IApplicationClaimTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var claims = _claimsBuilderFactory.Create(user).WithApplicationClaim(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(_request, claims, CancellationToken);
		var cachedPost = await ServiceScope.GetCacheByIdAsync(PostId, UserId, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostLikes_WhenRequestIsValid()
	{
		// Act
		await CommentApiClient.DeleteAsync(_request, _claims, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostLikes_WhenRequestAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCommentId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostLikes_WhenUserOwnsPost()
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostLikes_WhenUserOwnsPostAndIdIsValid(
		IStringTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithId(transformer).WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserApplicationClaimAdminData]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostLikes_WhenApplicationClaimIsValid(
		IApplicationClaimTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var claims = _claimsBuilderFactory.Create(user).WithApplicationClaim(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(_request, claims, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostComments_WhenRequestIsValid()
	{
		// Act
		await CommentApiClient.DeleteAsync(_request, _claims, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentIds, UserId, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostComments_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentIds, UserId, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostComments_WhenRequestAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCommentId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentIds, UserId, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostComments_WhenUserOwnsPost()
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentIds, UserId, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostComments_WhenUserOwnsPostAndIdIsValid(
		IStringTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithId(transformer).WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentIds, UserId, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserApplicationClaimAdminData]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostComments_WhenApplicationClaimIsValid(
		IApplicationClaimTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var claims = _claimsBuilderFactory.Create(user).WithApplicationClaim(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(_request, claims, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentIds, UserId, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenRequestIsValid()
	{
		// Act
		await CommentApiClient.DeleteAsync(_request, _claims, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentsPostCommentLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentsPostCommentLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenRequestAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCommentId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentsPostCommentLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenUserOwnsPost()
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentsPostCommentLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenUserOwnsPostAndIdIsValid(
		IStringTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithId(transformer).WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentsPostCommentLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserApplicationClaimAdminData]
	public async Task DeleteAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenApplicationClaimIsValid(
		IApplicationClaimTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var claims = _claimsBuilderFactory.Create(user).WithApplicationClaim(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(_request, claims, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(PostPostCommentsPostCommentLikeIds, UserId, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeletePostCommentPostCommentImages_WhenRequestIsValid()
	{
		// Act
		await CommentApiClient.DeleteAsync(_request, _claims, CancellationToken);
		var postCommentPostCommentImages = await ServiceScope.GetByIdRangeAsync(PostCommentPostCommentImageIds, CancellationToken);

		// Assert
		postCommentPostCommentImages.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeletePostCommentPostCommentImages_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var postCommentPostCommentImages = await ServiceScope.GetByIdRangeAsync(PostCommentPostCommentImageIds, CancellationToken);

		// Assert
		postCommentPostCommentImages.ShouldBeEmpty();
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeletePostCommentPostCommentImages_WhenRequestAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCommentId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var postCommentPostCommentImages = await ServiceScope.GetByIdRangeAsync(PostCommentPostCommentImageIds, CancellationToken);

		// Assert
		postCommentPostCommentImages.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeletePostCommentPostCommentImages_WhenUserOwnsPost()
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var postCommentPostCommentImages = await ServiceScope.GetByIdRangeAsync([.. postComment.PostCommentImages.Select(p => p.Id)], CancellationToken);

		// Assert
		postCommentPostCommentImages.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeletePostCommentPostCommentImages_WhenUserOwnsPostAndIdIsValid(
		IStringTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithId(transformer).WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var postCommentPostCommentImages = await ServiceScope.GetByIdRangeAsync([.. postComment.PostCommentImages.Select(p => p.Id)], CancellationToken);

		// Assert
		postCommentPostCommentImages.ShouldBeEmpty();
	}

	[Theory]
	[UserApplicationClaimAdminData]
	public async Task DeleteAsync_ShouldDeletePostCommentPostCommentImages_WhenApplicationClaimIsValid(
		IApplicationClaimTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var claims = _claimsBuilderFactory.Create(user).WithApplicationClaim(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(_request, claims, CancellationToken);
		var postCommentPostCommentImages = await ServiceScope.GetByIdRangeAsync(PostCommentPostCommentImageIds, CancellationToken);

		// Assert
		postCommentPostCommentImages.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeletePostCommentPostCommentLikes_WhenRequestIsValid()
	{
		// Act
		await CommentApiClient.DeleteAsync(_request, _claims, CancellationToken);
		var postCommentPostCommentLikes = await ServiceScope.GetByIdRangeAsync(PostCommentPostCommentLikeIds, CancellationToken);

		// Assert
		postCommentPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeletePostCommentPostCommentLikes_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var postCommentPostCommentLikes = await ServiceScope.GetByIdRangeAsync(PostCommentPostCommentLikeIds, CancellationToken);

		// Assert
		postCommentPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeletePostCommentPostCommentLikes_WhenRequestAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCommentId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var postCommentPostCommentLikes = await ServiceScope.GetByIdRangeAsync(PostCommentPostCommentLikeIds, CancellationToken);

		// Assert
		postCommentPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeletePostCommentPostCommentLikes_WhenUserOwnsPost()
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var postCommentPostCommentLikes = await ServiceScope.GetByIdRangeAsync([.. postComment.PostCommentLikes.Select(p => p.Id)], CancellationToken);

		// Assert
		postCommentPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeletePostCommentPostCommentLikes_WhenUserOwnsPostAndIdIsValid(
		IStringTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithId(transformer).WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);
		var postCommentPostCommentLikes = await ServiceScope.GetByIdRangeAsync([.. postComment.PostCommentLikes.Select(p => p.Id)], CancellationToken);

		// Assert
		postCommentPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserApplicationClaimAdminData]
	public async Task DeleteAsync_ShouldDeletePostCommentPostCommentLikes_WhenApplicationClaimIsValid(
		IApplicationClaimTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var claims = _claimsBuilderFactory.Create(user).WithApplicationClaim(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(_request, claims, CancellationToken);
		var postCommentPostCommentLikes = await ServiceScope.GetByIdRangeAsync(PostCommentPostCommentLikeIds, CancellationToken);

		// Assert
		postCommentPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldPublishPostCommentDeletedEvent_WhenRequestIsValid()
	{
		// Act
		await CommentApiClient.DeleteAsync(_request, _claims, CancellationToken);

		var eventRequest = await CommentEventClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_request, PostComment);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldPublishPostCommentDeletedEvent_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);

		var eventRequest = await CommentEventClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, PostComment);
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task DeleteAsync_ShouldPublishPostCommentDeletedEvent_WhenRequestAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCommentId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);

		var eventRequest = await CommentEventClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, PostComment);
	}

	[Fact]
	public async Task DeleteAsync_ShouldPublishPostCommentDeletedEvent_WhenUserOwnsPost()
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);

		var eventRequest = await CommentEventClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, postComment);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldPublishPostCommentDeletedEvent_WhenUserOwnsPostAndIdIsValid(
		IStringTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithId(transformer).WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);

		var eventRequest = await CommentEventClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, postComment);
	}

	[Theory]
	[UserApplicationClaimAdminData]
	public async Task DeleteAsync_ShouldPublishPostCommentDeletedEvent_WhenApplicationClaimIsValid(
		IApplicationClaimTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var claims = _claimsBuilderFactory.Create(user).WithApplicationClaim(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(_request, claims, CancellationToken);

		var eventRequest = await CommentEventClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_request, PostComment);
	}

	[Fact]
	public async Task DeleteAsync_ShouldPublishPostCommentDeletedNotification_WhenRequestIsValid()
	{
		// Act
		await CommentApiClient.DeleteAsync(_request, _claims, CancellationToken);

		var notificationRequest = await CommentNotificationClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_request, PostComment);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldPublishPostCommentDeletedNotification_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);

		var notificationRequest = await CommentNotificationClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, PostComment);
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task DeleteAsync_ShouldPublishPostCommentDeletedNotification_WhenRequestAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCommentId(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);

		var notificationRequest = await CommentNotificationClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, PostComment);
	}

	[Fact]
	public async Task DeleteAsync_ShouldPublishPostCommentDeletedNotification_WhenUserOwnsPost()
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);

		var notificationRequest = await CommentNotificationClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, postComment);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task DeleteAsync_ShouldPublishPostCommentDeletedNotification_WhenUserOwnsPostAndIdIsValid(
		IStringTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var postComment = PostCommentBuilderFactory.Create(Post, user).Build();
		await ServiceScope.AddAsync(postComment, CancellationToken);
		await ServiceScope.AddPostCommentCacheAsync(postComment, user.Id, CancellationToken);
		var request = _requestBuilder.WithId(transformer).WithCommentId(postComment.Id).Build();

		// Act
		await CommentApiClient.DeleteAsync(request, _claims, CancellationToken);

		var notificationRequest = await CommentNotificationClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, postComment);
	}

	[Theory]
	[UserApplicationClaimAdminData]
	public async Task DeleteAsync_ShouldPublishPostCommentDeletedNotification_WhenApplicationClaimIsValid(
		IApplicationClaimTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create().Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var claims = _claimsBuilderFactory.Create(user).WithApplicationClaim(transformer).Build();

		// Act
		await CommentApiClient.DeleteAsync(_request, claims, CancellationToken);

		var notificationRequest = await CommentNotificationClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_request, PostComment);
	}
}
