namespace InstaConnect.Chats.Presentation.Tests.Unit.Features.ChatMessages.Controllers.v1;

public class GetAllCurrentChatMessagesControllerUnitTests : BaseChatMessagePresentationQueryUnitTest
{
	private readonly GetAllCurrentChatMessagesApiRequestBuilderFactory _requestBuilderFactory;
	private readonly GetAllCurrentChatMessagesApiRequestBuilder _requestBuilder;
	private readonly GetAllCurrentChatMessagesApiRequest _request;

	private readonly ChatMessageQueryController _controller;

	public GetAllCurrentChatMessagesControllerUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(ChatMessage, UserId);
		_request = _requestBuilder.Build();

		_controller = new(Mapper, Sender);

		Sender.SetupSendAsync(_request, Chat, ChatMessages, CancellationToken);
	}

	[Fact]
	public async Task GetAllCurrentAsync_ShouldReturnOkStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await _controller.GetAllCurrentAsync(_request, CancellationToken);

		// Assert
		response.ShouldBeActionResultWithOkStatusCode();
	}

	[Fact]
	public async Task GetAllCurrentAsync_ShouldReturnResponse_WhenRequestIsValid()
	{
		// Act
		var response = await _controller.GetAllCurrentAsync(_request, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, Chat, ChatMessages);
	}

	[Fact]
	public async Task GetAllCurrentAsync_ShouldCallTheSenderSendAsync_WhenRequestIsValid()
	{
		// Act
		await _controller.GetAllCurrentAsync(_request, CancellationToken);

		// Assert
		await Sender.ShouldHaveReceivedOneSendAsync(_request, CancellationToken);
	}
}
