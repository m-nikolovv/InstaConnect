using InstaConnect.Common.Domain.Features.ValueObjects.Models;
using InstaConnect.Common.Infrastructure.Tests.Features.Builders;

namespace InstaConnect.Follows.Infrastructure.Tests.Integration.Features.Users.Repositories;

public class GetUserByNameCommandRepositoryIntegrationTests : BaseUserInfrastructureCommandIntegrationTest
{
	private readonly NameBuilderFactory _nameBuilderFactory;
	private readonly NameBuilder _nameBuilder;
	private readonly Name _name;

	private readonly UserInclude _include;

	public GetUserByNameCommandRepositoryIntegrationTests(FollowsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_nameBuilderFactory = new();
		_nameBuilder = _nameBuilderFactory.Create(Follower.Name);
		_name = _nameBuilder.Build();

		_include = IncludeBuilderFactory.Create().WithFollowers().WithFollowings().Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupGetUserByIdAsync(Follower, CancellationToken);
	}

	[Fact]
	public async Task GetByNameAsync_ShouldReturnNull_WhenNameIsInvalid()
	{
		// Arrange
		await ServiceScope.DeleteAsync(Follower, CancellationToken);

		// Act
		var response = await Repository.GetByNameAsync(_name, _include, CancellationToken);

		// Assert
		response.ShouldBeNull();
	}

	[Fact]
	public async Task GetByNameAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await Repository.GetByNameAsync(_name, _include, CancellationToken);

		// Assert
		response.ShouldSatisfy(_name, Follower);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task GetByNameAsync_ShouldReturnResponse_WhenCommandAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var name = _nameBuilder.WithName(transformer).Build();

		// Act
		var response = await Repository.GetByNameAsync(name, _include, CancellationToken);

		// Assert
		response.ShouldSatisfy(name, Follower);
	}
}
