namespace InstaConnect.Chats.Presentation.Tests.Features.ChatMessages.Builders;

public class DeleteCurrentChatMessageApiRequestBuilder
{
	private string _participantOneId;
	private string _participantTwoId;
	private string _messageId;

	public DeleteCurrentChatMessageApiRequestBuilder(ChatMessage chatMessage)
	{
		_participantOneId = chatMessage.Id.Id.ParticipantOneId.Id;
		_participantTwoId = chatMessage.Id.Id.ParticipantTwoId.Id;
		_messageId = chatMessage.Id.MessageId;
	}

	public DeleteCurrentChatMessageApiRequestBuilder WithParticipantOneId(UserId participantOneId, IStringTransformer? transformer = null)
	{
		_participantOneId = transformer.TryTransform(participantOneId.Id);

		return this;
	}

	public DeleteCurrentChatMessageApiRequestBuilder WithParticipantOneId(IStringTransformer transformer)
	{
		_participantOneId = transformer.Transform(_participantOneId);

		return this;
	}

	public DeleteCurrentChatMessageApiRequestBuilder WithParticipantTwoId(UserId participantTwoId, IStringTransformer? transformer = null)
	{
		_participantTwoId = transformer.TryTransform(participantTwoId.Id);

		return this;
	}

	public DeleteCurrentChatMessageApiRequestBuilder WithParticipantTwoId(IStringTransformer transformer)
	{
		_participantTwoId = transformer.Transform(_participantTwoId);

		return this;
	}

	public DeleteCurrentChatMessageApiRequestBuilder WithMessageId(ChatMessageId messageId, IStringTransformer? transformer = null)
	{
		_messageId = transformer.TryTransform(messageId.MessageId);

		return this;
	}

	public DeleteCurrentChatMessageApiRequestBuilder WithMessageId(IStringTransformer transformer)
	{
		_messageId = transformer.Transform(_messageId);

		return this;
	}

	public DeleteCurrentChatMessageApiRequest Build()
	{
		return new(_participantOneId, _participantTwoId, _messageId);
	}
}
