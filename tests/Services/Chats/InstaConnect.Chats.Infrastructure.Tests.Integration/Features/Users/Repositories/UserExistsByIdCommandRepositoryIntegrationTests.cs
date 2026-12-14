

namespace InstaConnect.Chats.Infrastructure.Tests.Integration.Features.Users.Repositories;

public class UserExistsByIdCommandRepositoryIntegrationTests : BaseUserInfrastructureCommandIntegrationTest
{
	public UserExistsByIdCommandRepositoryIntegrationTests(ChatsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupGetUserByIdAsync(ParticipantOne, CancellationToken);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldReturnNull_WhenIdIsInvalid()
	{
		// Arrange
		await ServiceScope.DeleteAsync(ParticipantOne, CancellationToken);

		// Act
		var response = await Repository.ExistsByIdAsync(ParticipantOneId, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		response.ShouldSatisfy(ParticipantOneId, user);
	}

	[Fact]
	public async Task ExistsByIdAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await Repository.ExistsByIdAsync(ParticipantOneId, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		response.ShouldSatisfy(ParticipantOneId, user);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task ExistsByIdAsync_ShouldReturnResponse_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var id = ParticipantOneIdBuilder.WithId(transformer).Build();

		// Act
		var response = await Repository.ExistsByIdAsync(id, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		response.ShouldSatisfy(id, user);
	}
}
