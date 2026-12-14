namespace InstaConnect.Chats.Presentation.Tests.Features.Chats.Builders;

public class GetCurrentChatByIdApiRequestBuilder
{
	private string _participantTwoId;
	private string _currentUserId;

	public GetCurrentChatByIdApiRequestBuilder(Chat chat)
	{
		_participantTwoId = chat.Id.ParticipantTwoId.Id;
		_currentUserId = chat.Id.ParticipantOneId.Id;
	}

	public GetCurrentChatByIdApiRequestBuilder WithParticipantTwoId(UserId participantTwoId, IStringTransformer? transformer = null)
	{
		_participantTwoId = transformer.TryTransform(participantTwoId.Id);

		return this;
	}

	public GetCurrentChatByIdApiRequestBuilder WithParticipantTwoId(IStringTransformer transformer)
	{
		_participantTwoId = transformer.Transform(_participantTwoId);

		return this;
	}

	public GetCurrentChatByIdApiRequestBuilder WithCurrentUserId(UserId userId, IStringTransformer? transformer = null)
	{
		_currentUserId = transformer.TryTransform(userId.Id);

		return this;
	}

	public GetCurrentChatByIdApiRequestBuilder WithCurrentUserId(IStringTransformer transformer)
	{
		_currentUserId = transformer.Transform(_currentUserId);

		return this;
	}

	public GetCurrentChatByIdApiRequest Build()
	{
		return new(_participantTwoId, _currentUserId);
	}
}
