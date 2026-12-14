namespace InstaConnect.Follows.Presentation.Tests.Unit.Features.Follows.Controllers.v1;


public class DeleteCurrentFollowControllerUnitTests : BaseFollowPresentationCommandUnitTest
{
	private readonly DeleteCurrentFollowApiRequestBuilderFactory _requestBuilderFactory;
	private readonly DeleteCurrentFollowApiRequestBuilder _requestBuilder;
	private readonly DeleteCurrentFollowApiRequest _request;

	private readonly FollowCommandController _controller;

	public DeleteCurrentFollowControllerUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(Follow);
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
