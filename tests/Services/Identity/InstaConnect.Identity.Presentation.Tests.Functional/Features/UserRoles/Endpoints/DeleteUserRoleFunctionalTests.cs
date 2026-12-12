using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Tests.Features.DataAttributes.RoleCollections.Base;
using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Builders;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.UserRoles.Utilities;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.Users.Builders;
using InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.Roles;
using InstaConnect.Identity.Tests.Features.Users.DataAttributes.Roles;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.UserRoles.Endpoints;

public class DeleteUserRoleFunctionalTests : BaseUserRolePresentationCommandFunctionalTest
{
	private readonly DeleteUserRoleApiRequestBuilderFactory _requestBuilderFactory;
	private readonly DeleteUserRoleApiRequestBuilder _requestBuilder;
	private readonly DeleteUserRoleApiRequest _request;

	private readonly AccessTokenBuilderFactory _accessTokenBuilderFactory;
	private readonly AccessTokenBuilder _accessTokenBuilder;
	private readonly AccessToken _accessToken;

	public DeleteUserRoleFunctionalTests(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(UserRole);
		_request = _requestBuilder.Build();

		_accessTokenBuilderFactory = new(BaseAccessTokenGenerator);
		_accessTokenBuilder = _accessTokenBuilderFactory.Create(User).WithAdminRole();
		_accessToken = _accessTokenBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupDeleteUserRoleAsync(
			User,
			UserRole,
			CancellationToken);
		await ServiceScope.SetupDeleteUserRoleCacheAsync(UserRole, UserId, CancellationToken);
		await base.InitializeAsync();
	}

	[Fact]
	public async Task DeleteAsync_ShouldReturnUnauthorizedStatusCode_WhenRequestIsUnauthorized()
	{
		// Act
		var response = await RoleApiClient.DeleteStatusCodeAsync(_request, CancellationToken);

		// Assert
		response.ShouldBeUnauthorized();
	}

	[Theory]
	[UserRolesEmptyData]
	public async Task DeleteAsync_ShouldHaveForbiddenStatusCode_WhenRoleIsInvalid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		var response = await RoleApiClient.DeleteStatusCodeAsync(_request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeForbidden();
	}

	[Theory]
	[UserIdTooShortData]
	[UserIdTooLongData]
	public async Task DeleteAsync_ShouldHaveBadRequestStatusCode_WhenIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.DeleteStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[UserIdTooShortWithMessageData]
	[UserIdTooLongWithMessageData]
	public async Task DeleteAsync_ShouldHaveBadRequestProblemDetails_WhenIdIsInvalid(
		IStringTransformer transformer,
		IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.DeleteProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForId(request, messageTransformer);
	}

	[Theory]
	[UserRoleRoleEmptyData]
	public async Task DeleteAsync_ShouldHaveBadRequestStatusCode_WhenRoleIsInvalid(IEnumTransformer<Role> transformer)
	{
		// Arrange
		var request = _requestBuilder.WithRole(transformer).Build();

		// Act
		var response = await RoleApiClient.DeleteStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[UserRoleRoleEmptyWithMessageData]
	public async Task DeleteAsync_ShouldHaveBadRequestProblemDetails_WhenRoleIsInvalid(
		IEnumTransformer<Role> transformer,
		IEnumMessageTransformer<Role> messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithRole(transformer).Build();

		// Act
		var response = await RoleApiClient.DeleteProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForRole(request, messageTransformer);
	}

	[Fact]
	public async Task DeleteAsync_ShouldHaveNotFoundStatusCode_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Act
		var response = await RoleApiClient.DeleteStatusCodeAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeNotFound();
	}

	[Fact]
	public async Task DeleteAsync_ShouldHaveUserNotFoundProblemDetails_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Act
		var response = await RoleApiClient.DeleteProblemDetailsAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyUserNotFound(_request);
	}

	[Fact]
	public async Task DeleteAsync_ShouldHaveNotFoundStatusCode_WhenUserRoleNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(UserRole, CancellationToken);

		// Act
		var response = await RoleApiClient.DeleteStatusCodeAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeNotFound();
	}

	[Fact]
	public async Task DeleteAsync_ShouldHaveUserRoleNotFoundProblemDetails_WhenUserRoleNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(UserRole, CancellationToken);

		// Act
		var response = await RoleApiClient.DeleteProblemDetailsAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyUserRoleNotFound(_request);
	}

	[Fact]
	public async Task DeleteAsync_ShouldHaveNoContentStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await RoleApiClient.DeleteStatusCodeAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeNoContent();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldHaveNoContentStatusCode_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.DeleteStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeNoContent();
	}

	[Theory]
	[UserRolesAdminData]
	public async Task DeleteAsync_ShouldHaveNoContentStatusCode_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		var response = await RoleApiClient.DeleteStatusCodeAsync(_request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeNoContent();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteUserRole_WhenRequestIsValid()
	{
		// Act
		await RoleApiClient.DeleteAsync(_request, _accessToken, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(UserRoleId, CancellationToken);

		// Assert
		userRole.ShouldBeNull();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteUserRole_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await RoleApiClient.DeleteAsync(request, _accessToken, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(UserRoleId, CancellationToken);

		// Assert
		userRole.ShouldBeNull();
	}

	[Theory]
	[UserRolesAdminData]
	public async Task DeleteAsync_ShouldDeleteUserRole_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		await RoleApiClient.DeleteAsync(_request, accessToken, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(UserRoleId, CancellationToken);

		// Assert
		userRole.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedUserRole_WhenRequestIsValid()
	{
		// Act
		await RoleApiClient.DeleteAsync(_request, _accessToken, CancellationToken);
		var cachedUserRole = await ServiceScope.GetCacheByIdAsync(UserRoleId, UserId, CancellationToken);

		// Assert
		cachedUserRole.ShouldBeNull();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedUserRole_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await RoleApiClient.DeleteAsync(request, _accessToken, CancellationToken);
		var cachedUserRole = await ServiceScope.GetCacheByIdAsync(UserRoleId, UserId, CancellationToken);

		// Assert
		cachedUserRole.ShouldBeNull();
	}

	[Theory]
	[UserRolesAdminData]
	public async Task DeleteAsync_ShouldDeleteCachedUserRole_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		await RoleApiClient.DeleteAsync(_request, accessToken, CancellationToken);
		var cachedUserRole = await ServiceScope.GetCacheByIdAsync(UserRoleId, UserId, CancellationToken);

		// Assert
		cachedUserRole.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldPublishUserRoleDeletedEvent_WhenRequestIsValid()
	{
		// Act
		await RoleApiClient.DeleteAsync(_request, _accessToken, CancellationToken);
		var eventRequest = await RoleEventClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_request, UserRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldPublishUserRoleDeletedEvent_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await RoleApiClient.DeleteAsync(request, _accessToken, CancellationToken);
		var eventRequest = await RoleEventClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, UserRole);
	}

	[Theory]
	[UserRolesAdminData]
	public async Task DeleteAsync_ShouldPublishUserRoleDeletedEvent_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		await RoleApiClient.DeleteAsync(_request, accessToken, CancellationToken);
		var eventRequest = await RoleEventClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_request, UserRole);
	}

	[Fact]
	public async Task DeleteAsync_ShouldPublishUserRoleDeletedNotification_WhenRequestIsValid()
	{
		// Act
		await RoleApiClient.DeleteAsync(_request, _accessToken, CancellationToken);
		var notificationRequest = await RoleNotificationClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_request, UserRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldPublishUserRoleDeletedNotification_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await RoleApiClient.DeleteAsync(request, _accessToken, CancellationToken);
		var notificationRequest = await RoleNotificationClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, UserRole);
	}

	[Theory]
	[UserRolesAdminData]
	public async Task DeleteAsync_ShouldPublishUserRoleDeletedNotification_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		await RoleApiClient.DeleteAsync(_request, accessToken, CancellationToken);
		var notificationRequest = await RoleNotificationClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_request, UserRole);
	}
}
