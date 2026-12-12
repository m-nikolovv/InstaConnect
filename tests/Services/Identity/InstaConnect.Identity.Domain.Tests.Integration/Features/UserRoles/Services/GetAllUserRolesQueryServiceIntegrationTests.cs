using InstaConnect.Identity.Domain.Features.UserRoles.Models.Entities;
using InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Domain.Tests.Features.UserRoles.Assertions;
using InstaConnect.Identity.Domain.Tests.Features.UserRoles.Builders;
using InstaConnect.Identity.Domain.Tests.Integration.Features.UserRoles.Utilities;
using InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.SortOrder;
using InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.SortTerm;

namespace InstaConnect.Identity.Domain.Tests.Integration.Features.UserRoles.Services;

public class GetAllUserRolesQueryServiceIntegrationTests : BaseUserRoleDomainQueryIntegrationTest
{
	private readonly GetAllUserRolesQueryBuilderFactory _queryBuilderFactory;
	private readonly GetAllUserRolesQueryBuilder _queryBuilder;
	private readonly GetAllUserRolesQuery _query;

	public GetAllUserRolesQueryServiceIntegrationTests(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_queryBuilderFactory = new();
		_queryBuilder = _queryBuilderFactory.Create(UserRole, UserId);
		_query = _queryBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupGetAllUserRolesAsync(
			Users,
			UserRoles,
			CancellationToken);
	}

	[Fact]
	public async Task GetAllAsync_ShouldThrowUserNotFoundException_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Assert
		await Service.ShouldThrowUserNotFoundExceptionAsync(_query, CancellationToken);
	}

	[Fact]
	public async Task GetAllAsync_ShouldReturnResponse_WhenQueryIsValid()
	{
		// Act
		var response = await Service.GetAllAsync(_query, CancellationToken);

		// Assert
		response.ShouldSatisfy(_query, User, UserRoles);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetAllAsync_ShouldReturnResponse_WhenQueryAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var query = _queryBuilder.WithId(transformer).Build();

		// Act
		var response = await Service.GetAllAsync(query, CancellationToken);

		// Assert
		response.ShouldSatisfy(query, User, UserRoles);
	}

	[Theory]
	[UserIdNullData]
	[UserIdEmptyData]
	[UserIdDifferentCaseData]
	public async Task GetAllAsync_ShouldReturnResponse_WhenQueryAndCurrentUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var query = _queryBuilder.WithCurrentUserId(transformer).Build();

		// Act
		var response = await Service.GetAllAsync(query, CancellationToken);

		// Assert
		response.ShouldSatisfy(query, User, UserRoles);
	}

	[Theory]
	[UserRolesSortOrderWithAscendingTermData]
	[UserRolesSortOrderWithDescendingTermData]
	public async Task GetAllAsync_ShouldReturnResponse_WhenQueryAndSortOrderAreValid(
		IEnumTransformer<CommonSortOrder> transformer, ISortEnumTermTransformer<UserRole> termTransformer)
	{
		// Arrange
		var query = _queryBuilder.WithSortOrder(transformer).Build();

		// Act
		var response = await Service.GetAllAsync(query, CancellationToken);

		// Assert
		response.ShouldSatisfy(query, User, UserRoles, termTransformer);
	}

	[Theory]
	[UserRolesSortTermWithCreatedAtTermData]
	public async Task GetAllAsync_ShouldReturnResponse_WhenQueryAndSortTermAreValid(
		IEnumTransformer<UserRolesSortTerm> transformer, ISortEnumTermTransformer<UserRole> termTransformer)
	{
		// Arrange
		var query = _queryBuilder.WithSortTerm(transformer).Build();

		// Act
		var response = await Service.GetAllAsync(query, CancellationToken);

		// Assert
		response.ShouldSatisfy(query, User, UserRoles, termTransformer);
	}
}
