namespace InstaConnect.Chats.Presentation.Tests.Unit.Features.ChatMessages.Controllers.v1;


public class DeleteCurrentChatMessageControllerUnitTests : BaseChatMessagePresentationCommandUnitTest
{
	private readonly DeleteCurrentChatMessageApiRequestBuilderFactory _requestBuilderFactory;
	private readonly DeleteCurrentChatMessageApiRequestBuilder _requestBuilder;
	private readonly DeleteCurrentChatMessageApiRequest _request;

	private readonly ChatMessageCommandController _controller;

	public DeleteCurrentChatMessageControllerUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(ChatMessage);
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
