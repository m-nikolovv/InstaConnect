namespace InstaConnect.Chats.Tests.Features.Chats.Utilities;

public static class ChatReference
{
	extension(ICollection<Chat> chats)
	{
		public ICollection<Chat> SetParticipantOne()
		{
			foreach (var chat in chats)
			{
				chat.SetParticipantOne();
			}

			return chats;
		}

		public ICollection<Chat> SetParticipantTwo()
		{
			foreach (var chat in chats)
			{
				chat.SetParticipantTwo();
			}

			return chats;
		}

		public ICollection<ChatMessage> ChatMessages => [.. chats.SelectMany(c => c.ChatMessages)];

		public Chat FirstNot(Chat chat)
		{
			return chats.First(c => c.Id != chat.Id);
		}

		public Chat FirstByParticipantOneAndNotParticipantTwo(User participantOne, User participantTwo)
		{
			return chats.First(c => c.Id.ParticipantOneId == participantOne.Id && c.Id.ParticipantTwoId != participantTwo.Id);
		}

		public Chat FirstByParticipantTwoAndNotParticipantOne(User participantTwo, User participantOne)
		{
			return chats.First(c => c.Id.ParticipantTwoId == participantTwo.Id && c.Id.ParticipantOneId != participantOne.Id);
		}
	}

	extension(Chat? chat)
	{
		public Chat? SetParticipantOne()
		{
			chat?.ParticipantOne?.AddChat(chat);

			return chat;
		}

		public Chat? SetParticipantTwo()
		{
			chat?.ParticipantTwo?.AddChat(chat);

			return chat;
		}
	}
}
