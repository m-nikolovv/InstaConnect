using InstaConnect.Chats.Presentation.Features.Chats.Controllers.v1;
using InstaConnect.Chats.Presentation.Features.Chats.Models.Requests;
using InstaConnect.Chats.Presentation.Tests.Features.Chats.Builders;
using InstaConnect.Chats.Presentation.Tests.Unit.Features.Chats.Utilities;

namespace InstaConnect.Chats.Presentation.Tests.Unit.Features.Chats.Controllers.v1;

public class GetAllCurrentChatsControllerUnitTests : BaseChatPresentationQueryUnitTest
{
	private readonly GetAllCurrentChatsApiRequestBuilderFactory _requestBuilderFactory;
	private readonly GetAllCurrentChatsApiRequestBuilder _requestBuilder;
	private readonly GetAllCurrentChatsApiRequest _request;

	private readonly ChatQueryController _controller;

	public GetAllCurrentChatsControllerUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(Chat, UserId);
		_request = _requestBuilder.Build();

		_controller = new(Mapper, Sender);

		Sender.SetupSendAsync(_request, ParticipantOne, Chats, CancellationToken);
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
		response.ShouldSatisfy(_request, ParticipantOne, Chats);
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
