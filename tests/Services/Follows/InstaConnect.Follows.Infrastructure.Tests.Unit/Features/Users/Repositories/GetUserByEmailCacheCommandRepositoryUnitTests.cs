using InstaConnect.Common.Domain.Features.ValueObjects.Models;
using InstaConnect.Common.Infrastructure.Tests.Features.Builders;
using InstaConnect.Follows.Domain.Features.Users.Models.Entities;

namespace InstaConnect.Follows.Infrastructure.Tests.Unit.Features.Users.Repositories;

public class GetUserByEmailCacheCommandRepositoryUnitTests : BaseUserInfrastructureCommandUnitTest
{
	private readonly EmailBuilderFactory _emailBuilderFactory;
	private readonly EmailBuilder _emailBuilder;
	private readonly Email _email;

	private readonly UserInclude _include;

	private readonly UserCacheCommandRepository _repository;

	public GetUserByEmailCacheCommandRepositoryUnitTests()
	{
		_emailBuilderFactory = new();
		_emailBuilder = _emailBuilderFactory.Create(User.Email);
		_email = _emailBuilder.Build();

		_include = IncludeBuilderFactory.Create().WithFollowers().WithFollowings().Build();

		_repository = new(CacheHandler, new UserCommandRepository(Collection, IncludeBuilderFactory));

		Collection.SetupAggregateFluent(_email, Fluent);
		Fluent.SetupInclude(_email, _include);
		Fluent.SetupMatch(_email);
		Fluent.SetupFirstOrDefaultAsync(_email, User, CancellationToken);
	}

	[Fact]
	public async Task GetByEmailAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await _repository.GetByEmailAsync(_email, _include, CancellationToken);

		// Assert
		response.ShouldSatisfy(_email, User);
	}

	[Fact]
	public async Task GetByEmailAsync_ShouldCallTheCollectionAggregateFluent_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByEmailAsync(_email, _include, CancellationToken);

		// Assert
		Collection.ShouldHaveReceivedOneAggregateFluent(_email);
	}

	[Fact]
	public async Task GetByEmailAsync_ShouldCallTheFluentInclude_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByEmailAsync(_email, _include, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneInclude(_email, _include);
	}

	[Fact]
	public async Task GetByEmailAsync_ShouldCallTheFluentMatch_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByEmailAsync(_email, _include, CancellationToken);

		// Assert
		Fluent.ShouldHaveReceivedOneMatch(_email);
	}

	[Fact]
	public async Task GetByEmailAsync_ShouldCallTheFluentFirstOrDefaultAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.GetByEmailAsync(_email, _include, CancellationToken);

		// Assert
		await Fluent.ShouldHaveReceivedOneFirstOrDefaultAsync(_email, CancellationToken);
	}
}
