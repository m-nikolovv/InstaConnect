namespace InstaConnect.Posts.Presentation.Tests.Unit.Features.PostCommentLikes.Controllers.v1;

public class AddPostCommentLikeControllerUnitTests : BasePostCommentLikePresentationCommandUnitTest
{
	private readonly AddPostCommentLikeApiRequestBuilderFactory _requestBuilderFactory;
	private readonly AddPostCommentLikeApiRequestBuilder _requestBuilder;
	private readonly AddPostCommentLikeApiRequest _request;

	private readonly PostCommentLikeCommandController _controller;

	public AddPostCommentLikeControllerUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(PostComment, User);
		_request = _requestBuilder.Build();

		_controller = new(Mapper, Sender);

		Sender.SetupSendAsync(_request, PostCommentLike, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldReturnCreatedStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await _controller.AddAsync(_request, CancellationToken);

		// Assert
		response.ShouldBeActionResultWithCreatedStatusCode();
	}

	[Fact]
	public async Task AddAsync_ShouldReturnResponse_WhenRequestIsValid()
	{
		// Act
		var response = await _controller.AddAsync(_request, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, PostCommentLike);
	}

	[Fact]
	public async Task AddAsync_ShouldCallTheSenderSendAsync_WhenRequestIsValid()
	{
		// Act
		await _controller.AddAsync(_request, CancellationToken);

		// Assert
		await Sender.ShouldHaveReceivedOneSendAsync(_request, CancellationToken);
	}
}
