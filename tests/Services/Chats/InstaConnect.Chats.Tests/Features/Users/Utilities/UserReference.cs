using InstaConnect.Chats.Domain.Features.ChatMessages.Extensions;

namespace InstaConnect.Chats.Tests.Features.Users.Utilities;

public static class UserReference
{
	extension(ICollection<User> users)
	{
		public User FirstNot(User user)
		{
			return users.First(u => u.Id != user.Id);
		}
	}

	extension(User? user)
	{
		public User? SetChats()
		{
			user?.Chats.SetParticipantOne().SetParticipantTwo();

			return user;
		}

		public User? SetChatMessages()
		{
			user?.ChatMessages.AddSender(user).SetChat();

			return user;
		}
	}
}
