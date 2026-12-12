using InstaConnect.Identity.Domain.Features.UserRoles.Helpers;
using InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Domain.Tests.Features.UserRoles.Assertions;
using InstaConnect.Identity.Domain.Tests.Features.UserRoles.Builders;
using InstaConnect.Identity.Domain.Tests.Unit.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Domain.Tests.Unit.Features.UserRoles.Services;

public class GetAllUserRolesQueryServiceUnitTests : BaseUserRoleDomainQueryUnitTest
{
	private readonly GetAllUserRolesQueryBuilderFactory _queryBuilderFactory;
	private readonly GetAllUserRolesQueryBuilder _queryBuilder;
	private readonly GetAllUserRolesQuery _query;

	private readonly UserRoleQueryService _service;

	public GetAllUserRolesQueryServiceUnitTests()
	{
		_queryBuilderFactory = new();
		_queryBuilder = _queryBuilderFactory.Create(UserRole, UserId);
		_query = _queryBuilder.Build();

		_service = new(Repository, RoleRepository, CollectionResponseFactory);

		Repository.SetupGetByIdAsync(_query, User, CancellationToken);
		RoleRepository.SetupGetAllAsync(_query, UserRoles, CancellationToken);
		RoleRepository.SetupGetTotalCountAsync(_query, UserRoles, CancellationToken);
	}

	[Fact]
	public async Task GetAllAsync_ShouldThrowUserNotFoundException_WhenUserNotFound()
	{
		// Arrange
		Repository.RemoveGetByIdAsync(_query, User, CancellationToken);

		// Assert
		await _service.ShouldThrowUserNotFoundExceptionAsync(_query, CancellationToken);
	}

	[Fact]
	public async Task GetAllAsync_ShouldReturnResponse_WhenQueryIsValid()
	{
		// Act
		var response = await _service.GetAllAsync(_query, CancellationToken);

		// Assert
		response.ShouldSatisfy(_query, User, UserRoles);
	}

	[Fact]
	public async Task GetAllAsync_ShouldCallTheRepositoryGetByIdAsync_WhenQueryIsValid()
	{
		// Act
		await _service.GetAllAsync(_query, CancellationToken);

		// Assert
		await Repository.ShouldHaveReceivedOneGetByIdAsync(_query, CancellationToken);
	}

	[Fact]
	public async Task GetAllAsync_ShouldCallTheRoleRepositoryGetAllAsync_WhenQueryIsValid()
	{
		// Act
		await _service.GetAllAsync(_query, CancellationToken);

		// Assert
		await RoleRepository.ShouldHaveReceivedOneGetAllAsync(_query, CancellationToken);
	}

	[Fact]
	public async Task GetAllAsync_ShouldCallTheRoleRepositoryGetTotalCountAsync_WhenQueryIsValid()
	{
		// Act
		await _service.GetAllAsync(_query, CancellationToken);

		// Assert
		await RoleRepository.ShouldHaveReceivedOneGetTotalCountAsync(_query, CancellationToken);
	}
}
