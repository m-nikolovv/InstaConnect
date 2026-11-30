using InstaConnect.Posts.Domain.Tests.Features.PostCommentLikes.Utilities;
using InstaConnect.Posts.Tests.Features.PostCommentLikes.Assertions;

namespace InstaConnect.Posts.Domain.Tests.Integration.Features.PostCommentLikes.Services;

public class AddPostCommentLikeCommandServiceIntegrationTests : BasePostCommentLikeDomainCommandIntegrationTest
{
	private readonly AddPostCommentLikeCommandBuilderFactory _commandBuilderFactory;
	private readonly AddPostCommentLikeCommandBuilder _commandBuilder;
	private readonly AddPostCommentLikeCommand _command;

	public AddPostCommentLikeCommandServiceIntegrationTests(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_commandBuilderFactory = new();
		_commandBuilder = _commandBuilderFactory.Create(PostComment, User);
		_command = _commandBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupAddAsync(
			_command,
			User,
			Post,
			PostComment,
			CancellationToken);
		await ServiceScope.SetupAddCacheAsync(
			_command,
			PostComment,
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
	public async Task AddAsync_ShouldThrowPostCommentNotFoundException_WhenPostCommentNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(PostComment, CancellationToken);

		// Assert
		await Service.ShouldThrowPostCommentNotFoundExceptionAsync(_command, CancellationToken);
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
	public async Task AddAsync_ShouldThrowPostCommentLikeAlreadyExistsException_WhenPostCommentLikeAlreadyExists()
	{
		// Arrange
		await ServiceScope.AddAsync(PostCommentLike, CancellationToken);

		// Assert
		await Service.ShouldThrowPostCommentLikeAlreadyExistsExceptionAsync(_command, CancellationToken);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldThrowPostCommentLikeAlreadyExistsException_WhenPostCommentLikeAlreadyExistsAndIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		await ServiceScope.AddAsync(PostCommentLike, CancellationToken);
		var command = _commandBuilder.WithId(transformer).Build();

		// Assert
		await Service.ShouldThrowPostCommentLikeAlreadyExistsExceptionAsync(command, CancellationToken);
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task AddAsync_ShouldThrowPostCommentLikeAlreadyExistsException_WhenPostCommentLikeAlreadyExistsAndCommentIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		await ServiceScope.AddAsync(PostCommentLike, CancellationToken);
		var command = _commandBuilder.WithCommentId(transformer).Build();

		// Assert
		await Service.ShouldThrowPostCommentLikeAlreadyExistsExceptionAsync(command, CancellationToken);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldThrowPostCommentLikeAlreadyExistsException_WhenPostCommentLikeAlreadyExistsAndUserIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		await ServiceScope.AddAsync(PostCommentLike, CancellationToken);
		var command = _commandBuilder.WithUserId(transformer).Build();

		// Assert
		await Service.ShouldThrowPostCommentLikeAlreadyExistsExceptionAsync(command, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await Service.AddAsync(_command, CancellationToken);
		var postCommentLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(_command, postCommentLike);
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
		var postCommentLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, postCommentLike);
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task AddAsync_ShouldReturnResponse_WhenCommandAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithCommentId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postCommentLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, postCommentLike);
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
		var postCommentLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, postCommentLike);
	}

	[Fact]
	public async Task AddAsync_ShouldAddPostCommentLike_WhenCommandIsValid()
	{
		// Act
		var response = await Service.AddAsync(_command, CancellationToken);
		var postCommentLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postCommentLike.ShouldSatisfy(_command);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldAddPostCommentLike_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postCommentLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postCommentLike.ShouldSatisfy(command);
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task AddAsync_ShouldAddPostCommentLike_WhenCommandAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithCommentId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postCommentLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postCommentLike.ShouldSatisfy(command);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldAddPostCommentLike_WhenCommandAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithUserId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postCommentLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		postCommentLike.ShouldSatisfy(command);
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedPostComment_WhenCommandIsValid()
	{
		// Act
		await Service.AddAsync(_command, CancellationToken);
		var cachedPostComment = await ServiceScope.GetCacheByIdAsync(_command, PostComment.Id, CancellationToken);

		// Assert
		cachedPostComment.ShouldBeNull();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostComment_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();
		await ServiceScope.AddPostCommentCacheAsync(command, PostComment, CancellationToken);

		// Act
		await Service.AddAsync(command, CancellationToken);
		var cachedPostComment = await ServiceScope.GetCacheByIdAsync(command, PostComment.Id, CancellationToken);

		// Assert
		cachedPostComment.ShouldBeNull();
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostComment_WhenCommandAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithCommentId(transformer).Build();
		await ServiceScope.AddPostCommentCacheAsync(command, PostComment, CancellationToken);

		// Act
		await Service.AddAsync(command, CancellationToken);
		var cachedPostComment = await ServiceScope.GetCacheByIdAsync(command, PostComment.Id, CancellationToken);

		// Assert
		cachedPostComment.ShouldBeNull();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostComment_WhenCommandAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithUserId(transformer).Build();
		await ServiceScope.AddPostCommentCacheAsync(command, PostComment, CancellationToken);

		// Act
		await Service.AddAsync(command, CancellationToken);
		var cachedPostComment = await ServiceScope.GetCacheByIdAsync(command, PostComment.Id, CancellationToken);

		// Assert
		cachedPostComment.ShouldBeNull();
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedPostCommentPostCommentLikes_WhenCommandIsValid()
	{
		// Act
		await Service.AddAsync(_command, CancellationToken);
		var cachedPostCommentPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(_command, PostCommentPostCommentLikeIds, CancellationToken);

		// Assert
		cachedPostCommentPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostCommentPostCommentLikes_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(command, PostCommentPostCommentLikes, CancellationToken);

		// Act
		await Service.AddAsync(command, CancellationToken);
		var cachedPostCommentPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(command, PostCommentPostCommentLikeIds, CancellationToken);

		// Assert
		cachedPostCommentPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostCommentPostCommentLikes_WhenCommandAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithCommentId(transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(command, PostCommentPostCommentLikes, CancellationToken);

		// Act
		await Service.AddAsync(command, CancellationToken);
		var cachedPostCommentPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(command, PostCommentPostCommentLikeIds, CancellationToken);

		// Assert
		cachedPostCommentPostCommentLikes.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedPostCommentPostCommentLikes_WhenCommandAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithUserId(transformer).Build();
		await ServiceScope.AddPostCommentLikeCacheRangeAsync(command, PostCommentPostCommentLikes, CancellationToken);

		// Act
		await Service.AddAsync(command, CancellationToken);
		var cachedPostCommentPostCommentLikes = await ServiceScope.GetCacheByIdRangeAsync(command, PostCommentPostCommentLikeIds, CancellationToken);

		// Assert
		cachedPostCommentPostCommentLikes.ShouldBeEmpty();
	}

	[Fact]
	public async Task AddAsync_ShouldPublishPostCommentLikeAddedEvent_WhenCommandIsValid()
	{
		// Act
		var response = await Service.AddAsync(_command, CancellationToken);
		var postCommentLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var eventRequest = await CommentLikeEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_command, postCommentLike);
	}

	[Fact]
	public async Task AddAsync_ShouldPublishPostCommentLikeAddedNotification_WhenCommandIsValid()
	{
		// Act
		var response = await Service.AddAsync(_command, CancellationToken);
		var postCommentLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var notificationRequest = await CommentLikeNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_command, postCommentLike);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostCommentLikeAddedEvent_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postCommentLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var eventRequest = await CommentLikeEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(command, postCommentLike);
	}

	[Theory]
	[PostIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostCommentLikeAddedNotification_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postCommentLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var notificationRequest = await CommentLikeNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(command, postCommentLike);
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostCommentLikeAddedEvent_WhenCommandAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithCommentId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postCommentLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var eventRequest = await CommentLikeEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(command, postCommentLike);
	}

	[Theory]
	[PostCommentIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostCommentLikeAddedNotification_WhenCommandAndCommentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithCommentId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postCommentLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var notificationRequest = await CommentLikeNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(command, postCommentLike);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostCommentLikeAddedEvent_WhenCommandAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithUserId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postCommentLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var eventRequest = await CommentLikeEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(command, postCommentLike);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishPostCommentLikeAddedNotification_WhenCommandAndUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithUserId(transformer).Build();

		// Act
		var response = await Service.AddAsync(command, CancellationToken);
		var postCommentLike = await ServiceScope.GetByIdAsync(response, CancellationToken);

		var notificationRequest = await CommentLikeNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(command, postCommentLike);
	}
}
