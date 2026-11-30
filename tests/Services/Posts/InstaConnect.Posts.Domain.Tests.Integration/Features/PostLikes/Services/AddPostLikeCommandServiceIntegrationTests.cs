using InstaConnect.Posts.Domain.Tests.Features.PostLikes.Utilities;
using InstaConnect.Posts.Tests.Features.PostLikes.Assertions;

namespace InstaConnect.Posts.Domain.Tests.Integration.Features.PostLikes.Services;

public class AddPostLikeCommandServiceIntegrationTests : BasePostLikeDomainCommandIntegrationTest
{
	private readonly AddPostLikeCommandBuilderFactory _commandBuilderFactory;
	private readonly AddPostLikeCommandBuilder _commandBuilder;
	private readonly AddPostLikeCommand _command;

	public AddPostLikeCommandServiceIntegrationTests(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_commandBuilderFactory = new();
		_commandBuilder = _commandBuilderFactory.Create(Post, User);
		_command = _commandBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupAddAsync(
			_command,
			User,
			Post,
			CancellationToken);
		await ServiceScope.SetupAddCacheAsync(
			_command,
			Post,
			PostLikes,
			PostComments,
			PostCommentLikes,
			CancellationToken);
		await base.InitializeAsync();
	}

	[Fact]
	public async Task AddAsync_ShouldThrowPostNotFoundException_WhenPostNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(Post, CancellationToken);

		// Assert
		await Service.ShouldThrowPostNotFoundExceptionAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldThrowUserNotFoundException_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Assert
		await Service.ShouldThrowUserNotFoundExceptionAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldThrowPostLikeAlreadyExistsException_WhenPostLikeAlreadyExists()
	{
		// Arrange
		await ServiceScope.AddAsync(PostLike, CancellationToken);

		// Assert
		await Service.ShouldThrowPostLikeAlreadyExistsExceptionAsync(_command, CancellationToken);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldThrowPostLikeAlreadyExistsException_WhenPostLikeAlreadyExistsAndIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		await ServiceScope.AddAsync(PostLike, CancellationToken);
		var command = _commandBuilder.WithId(transformer).Build();

		// Assert
		await Service.ShouldThrowPostLikeAlreadyExistsExceptionAsync(command, CancellationToken);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldThrowPostLikeAlreadyExistsException_WhenPostLikeAlreadyExistsAndUserIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		await ServiceScope.AddAsync(PostLike, CancellationToken);
		var command = _commandBuilder.WithUserId(transformer).Build();

		// Assert
		await Service.ShouldThrowPostLikeAlreadyExistsExceptionAsync(command, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await Service.AddAsync(_command, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(_command, postLike);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldReturnResponse_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, postLike);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldReturnResponse_WhenCommandAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithUserId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, postLike);
	}

	[Fact]
	public async Task AddAsync_ShouldAddPostLike_WhenCommandIsValid()
	{
		// Act
		var response = await Service.AddAsync(_command, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postLike.ShouldSatisfy(_command);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldAddPostLike_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postLike.ShouldSatisfy(command);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldAddPostLike_WhenCommandAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithUserId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postLike.ShouldSatisfy(command);
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedPost_WhenCommandIsValid()
	{
		// Act
		await Service.AddAsync(_command, CancellationToken);
		var cachedPost = await ServiceScope.GetCacheByIdAsync(_command, Post.Id, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPost_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();
		await ServiceScope.AddPostCacheAsync(command, Post, CancellationToken);

		// Act
		await Service.AddAsync(command, CancellationToken);
		var cachedPost = await ServiceScope.GetCacheByIdAsync(command, Post.Id, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPost_WhenCommandAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithUserId(transformer).Build();
		await ServiceScope.AddPostCacheAsync(command, Post, CancellationToken);

		// Act
		await Service.AddAsync(command, CancellationToken);
		var cachedPost = await ServiceScope.GetCacheByIdAsync(command, Post.Id, CancellationToken);

		// Assert
		cachedPost.ShouldBeNull();
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedPostPostLikes_WhenCommandIsValid()
	{
		// Act
		await Service.AddAsync(_command, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetCacheByIdRangeAsync(_command, PostPostLikeIds, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostPostLikes_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(command, PostPostLikes, CancellationToken);

		// Act
		await Service.AddAsync(command, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetCacheByIdRangeAsync(command, PostPostLikeIds, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostPostLikes_WhenCommandAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithUserId(transformer).Build();
		await ServiceScope.AddPostLikeCacheRangeAsync(command, PostPostLikes, CancellationToken);

		// Act
		await Service.AddAsync(command, CancellationToken);
		var cachedPostPostLikes = await ServiceScope.GetCacheByIdRangeAsync(command, PostPostLikeIds, CancellationToken);

		// Assert
		cachedPostPostLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedPostPostComments_WhenCommandIsValid()
	{
		// Act
		await Service.AddAsync(_command, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetCacheByIdRangeAsync(_command, PostPostCommentIds, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostPostComments_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(command, PostPostComments, CancellationToken);

		// Act
		await Service.AddAsync(command, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetCacheByIdRangeAsync(command, PostPostCommentIds, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostPostComments_WhenCommandAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithUserId(transformer).Build();
		await ServiceScope.AddPostCommentCacheRangeAsync(command, PostPostComments, CancellationToken);

		// Act
		await Service.AddAsync(command, CancellationToken);
		var cachedPostPostComments = await ServiceScope.GetCacheByIdRangeAsync(command, PostPostCommentIds, CancellationToken);

		// Assert
		cachedPostPostComments.ShouldBeEmpty();
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenCommandIsValid()
	{
		// Act
		await Service.AddAsync(_command, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(_command, PostPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(command, PostPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Service.AddAsync(command, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(command, PostPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostPostCommentsPostCommentLikes_WhenCommandAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithUserId(transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(command, PostPostCommentsPostCommentLikes, CancellationToken);

		// Act
		await Service.AddAsync(command, CancellationToken);
		var cachedPostPostCommentsPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(command, PostPostCommentsPostCommentLikeIds, CancellationToken);

		// Assert
		cachedPostPostCommentsPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task AddAsync_ShouldPublishPostLikeAddedEvent_WhenCommandIsValid()
	{
		// Act
		var response = await Service.AddAsync(_command, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var eventRequest = await LikeEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_command, postLike);
	}

	[Fact]
	public async Task AddAsync_ShouldPublishPostLikeAddedNotification_WhenCommandIsValid()
	{
		// Act
		var response = await Service.AddAsync(_command, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var notificationRequest = await LikeNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_command, postLike);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostLikeAddedEvent_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var eventRequest = await LikeEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(command, postLike);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostLikeAddedNotification_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var notificationRequest = await LikeNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(command, postLike);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostLikeAddedEvent_WhenCommandAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithUserId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var eventRequest = await LikeEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(command, postLike);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostLikeAddedNotification_WhenCommandAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithUserId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var notificationRequest = await LikeNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(command, postLike);
	}
}
