namespace InstaConnect.Posts.Presentation.Tests.Unit.Features.PostLikes.Controllers.v1;


public class DeleteCurrentPostLikeControllerUnitTests : BasePostLikePresentationCommandUnitTest
{
	private readonly DeleteCurrentPostLikeApiRequestBuilderFactory _requestBuilderFactory;
	private readonly DeleteCurrentPostLikeApiRequestBuilder _requestBuilder;
	private readonly DeleteCurrentPostLikeApiRequest _request;

	private readonly PostLikeCommandController _controller;

	public DeleteCurrentPostLikeControllerUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(PostLike);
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
