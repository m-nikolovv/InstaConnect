namespace InstaConnect.Chats.Infrastructure.Tests.Unit.Features.Users.Repositories;

public class UpdateUserCommandRepositoryUnitTests : BaseUserInfrastructureCommandUnitTest
{
	private readonly UserCommandRepository _repository;

	public UpdateUserCommandRepositoryUnitTests()
	{
		_repository = new(Collection, IncludeBuilderFactory);
	}

	[Fact]
	public async Task UpdateAsync_ShouldCallTheCollectionUpdateAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.UpdateAsync(ParticipantOne, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneUpdateAsync(ParticipantOne, CancellationToken);
	}
}
