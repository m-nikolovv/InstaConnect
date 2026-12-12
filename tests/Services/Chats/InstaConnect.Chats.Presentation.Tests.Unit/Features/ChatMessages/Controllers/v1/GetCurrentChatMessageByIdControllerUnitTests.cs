namespace InstaConnect.Chats.Presentation.Tests.Unit.Features.ChatMessages.Controllers.v1;

public class GetCurrentChatMessageByIdControllerUnitTests : BaseChatMessagePresentationQueryUnitTest
{
	private readonly GetCurrentChatMessageByIdApiRequestBuilderFactory _requestBuilderFactory;
	private readonly GetCurrentChatMessageByIdApiRequestBuilder _requestBuilder;
	private readonly GetCurrentChatMessageByIdApiRequest _request;

	private readonly ChatMessageQueryController _controller;

	public GetCurrentChatMessageByIdControllerUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(ChatMessage, UserId);
		_request = _requestBuilder.Build();

		_controller = new(Mapper, Sender);

		Sender.SetupSendAsync(_request, ChatMessage, CancellationToken);
	}

	[Fact]
	public async Task GetCurrentByIdAsync_ShouldReturnOkStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await _controller.GetCurrentByIdAsync(_request, CancellationToken);

		// Assert
		response.ShouldBeActionResultWithOkStatusCode();
	}

	[Fact]
	public async Task GetCurrentByIdAsync_ShouldReturnResponse_WhenRequestIsValid()
	{
		// Act
		var response = await _controller.GetCurrentByIdAsync(_request, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, ChatMessage);
	}

	[Fact]
	public async Task GetCurrentByIdAsync_ShouldCallTheSenderSendAsync_WhenRequestIsValid()
	{
		// Act
		await _controller.GetCurrentByIdAsync(_request, CancellationToken);

		// Assert
		await Sender.ShouldHaveReceivedOneSendAsync(_request, CancellationToken);
	}
}
