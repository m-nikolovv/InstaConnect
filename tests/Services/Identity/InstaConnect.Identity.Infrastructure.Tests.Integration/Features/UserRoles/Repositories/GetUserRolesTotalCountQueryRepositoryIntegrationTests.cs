using InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Infrastructure.Tests.Features.UserRoles.Builders;

namespace InstaConnect.Identity.Infrastructure.Tests.Integration.Features.UserRoles.Repositories;

public class GetUserRolesTotalCountQueryRepositoryIntegrationTests : BaseUserRoleInfrastructureQueryIntegrationTest
{
	private readonly UserRolesFilterQueryBuilderFactory _filterQueryBuilderFactory;
	private readonly UserRolesFilterQueryBuilder _filterQueryBuilder;
	private readonly UserRolesFilterQuery _filterQuery;

	public GetUserRolesTotalCountQueryRepositoryIntegrationTests(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_filterQueryBuilderFactory = new();
		_filterQueryBuilder = _filterQueryBuilderFactory.Create(UserRole);
		_filterQuery = _filterQueryBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupGetAllUserRolesAsync(Users, UserRoles, CancellationToken);
	}

	[Fact]
	public async Task GetTotalCountAsync_ShouldReturnResponse_WhenQueryIsValid()
	{
		// Act
		var response = await Repository.GetTotalCountAsync(_filterQuery, CancellationToken);

		// Assert
		response.ShouldSatisfy(_filterQuery, UserRoles);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetTotalCountAsync_ShouldReturnResponse_WhenQueryAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var filterQuery = _filterQueryBuilder.WithId(transformer).Build();

		// Act
		var response = await Repository.GetTotalCountAsync(filterQuery, CancellationToken);

		// Assert
		response.ShouldSatisfy(filterQuery, UserRoles);
	}
}
