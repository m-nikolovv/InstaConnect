namespace InstaConnect.Chats.Presentation.Tests.Features.ChatMessages.Builders;

public class GetCurrentChatMessageByIdApiRequestBuilder
{
	private string _participantTwoId;
	private string _messageId;
	private string _currentUserId;

	public GetCurrentChatMessageByIdApiRequestBuilder(ChatMessage chatMessage, UserId currentUserId)
	{
		_participantTwoId = chatMessage.Id.Id.ParticipantTwoId.Id;
		_messageId = chatMessage.Id.MessageId;
		_currentUserId = currentUserId.Id;
	}

	public GetCurrentChatMessageByIdApiRequestBuilder WithParticipantTwoId(UserId participantTwoId, IStringTransformer? transformer = null)
	{
		_participantTwoId = transformer.TryTransform(participantTwoId.Id);

		return this;
	}

	public GetCurrentChatMessageByIdApiRequestBuilder WithParticipantTwoId(IStringTransformer transformer)
	{
		_participantTwoId = transformer.Transform(_participantTwoId);

		return this;
	}

	public GetCurrentChatMessageByIdApiRequestBuilder WithMessageId(ChatMessageId messageId, IStringTransformer? transformer = null)
	{
		_messageId = transformer.TryTransform(messageId.MessageId);

		return this;
	}

	public GetCurrentChatMessageByIdApiRequestBuilder WithMessageId(IStringTransformer transformer)
	{
		_messageId = transformer.Transform(_messageId);

		return this;
	}

	public GetCurrentChatMessageByIdApiRequestBuilder WithCurrentUserId(UserId currentUserId, IStringTransformer? transformer = null)
	{
		_currentUserId = transformer.TryTransform(currentUserId.Id);

		return this;
	}

	public GetCurrentChatMessageByIdApiRequestBuilder WithCurrentUserId(IStringTransformer transformer)
	{
		_currentUserId = transformer.Transform(_currentUserId);

		return this;
	}

	public GetCurrentChatMessageByIdApiRequest Build()
	{
		return new(_participantTwoId, _messageId, _currentUserId);
	}
}
