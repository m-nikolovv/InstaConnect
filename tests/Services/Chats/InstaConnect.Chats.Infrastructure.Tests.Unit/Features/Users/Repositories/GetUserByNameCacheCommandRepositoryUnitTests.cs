using InstaConnect.Common.Domain.Features.ValueObjects.Models;
using InstaConnect.Common.Infrastructure.Tests.Features.Builders;

namespace InstaConnect.Chats.Infrastructure.Tests.Unit.Features.Users.Repositories;

public class GetUserByNameCacheCommandRepositoryUnitTests : BaseUserInfrastructureCommandUnitTest
{
	private readonly NameBuilderFactory _nameBuilderFactory;
	private readonly NameBuilder _nameBuilder;
	private readonly Name _name;

	private readonly UserInclude _include;

	private readonly UserCacheCommandRepository _repository;

	public GetUserByNameCacheCommandRepositoryUnitTests()
	{
		_nameBuilderFactory = new();
		_nameBuilder = _nameBuilderFactory.Create(ParticipantOne.Name);
		_name = _nameBuilder.Build();

		_include = IncludeBuilderFactory.Create().WithChats().WithChatMessages().Build();

		_repository = new(CacheHandler, new UserCommandRepository(Collection, IncludeBuilderFactory));

		Collection.SetupAggregateFluent(_name, Fluent);
		Fluent.SetupInclude(_name, _include);
		Fluent.SetupMatch(_name);
		Fluent.SetupFirstOrDefaultAsync(_name, ParticipantOne, CancellationToken);
	}

	[Fact]
	public async Task GetByNameAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await _repository.GetByNameAsync(_name, _include, CancellationToken);

		// Assert
		response.ShouldSatisfy(_name, ParticipantOne);
	}

	[Fact]
	public async Task GetByNameAsync_ShouldCallTheCollectionAggregateFluent_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByNameAsync(_name, _include, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(_name);
	}

	[Fact]
	public async Task GetByNameAsync_ShouldCallTheFluentInclude_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByNameAsync(_name, _include, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneInclude(_name, _include);
	}

	[Fact]
	public async Task GetByNameAsync_ShouldCallTheFluentMatch_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByNameAsync(_name, _include, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(_name);
	}

	[Fact]
	public async Task GetByNameAsync_ShouldCallTheFluentFirstOrDefaultAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByNameAsync(_name, _include, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneFirstOrDefaultAsync(_name, CancellationToken);
	}
}
