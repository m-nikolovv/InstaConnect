namespace InstaConnect.Posts.Presentation.Tests.Unit.Features.PostCommentLikes.Controllers.v1;

public class DeleteCurrentPostCommentLikeControllerUnitTests : BasePostCommentLikePresentationCommandUnitTest
{
	private readonly DeleteCurrentPostCommentLikeApiRequestBuilderFactory _requestBuilderFactory;
	private readonly DeleteCurrentPostCommentLikeApiRequestBuilder _requestBuilder;
	private readonly DeleteCurrentPostCommentLikeApiRequest _request;

	private readonly PostCommentLikeCommandController _controller;

	public DeleteCurrentPostCommentLikeControllerUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(PostCommentLike);
		_request = _requestBuilder.Build();

		_controller = new(Mapper, Sender);
	}

	[Fact]
	public async Task DeleteCurrentAsync_ShouldReturnNoContentStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await _controller.DeleteCurrentAsync(_request, CancellationToken);

		// Assert
		response.ShouldBeActionResultWithNoContentStatusCode();
	}

	[Fact]
	public async Task DeleteCurrentAsync_ShouldCallTheSenderSendAsync_WhenRequestIsValid()
	{
		// Act
		await _controller.DeleteCurrentAsync(_request, CancellationToken);

		// Assert
		await Sender.ShouldHaveReceivedOneSendAsync(_request, CancellationToken);
	}
}
