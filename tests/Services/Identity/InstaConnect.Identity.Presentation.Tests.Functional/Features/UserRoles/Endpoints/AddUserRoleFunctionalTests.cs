using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Tests.Features.DataAttributes.RoleCollections.Base;
using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Builders;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.UserRoles.Utilities;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.Users.Builders;
using InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.Roles;
using InstaConnect.Identity.Tests.Features.Users.DataAttributes.Roles;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.UserRoles.Endpoints;

public class AddUserRoleFunctionalTests : BaseUserRolePresentationCommandFunctionalTest
{
	private readonly AddUserRoleApiRequestBuilderFactory _requestBuilderFactory;
	private readonly AddUserRoleApiRequestBuilder _requestBuilder;
	private readonly AddUserRoleApiRequest _request;

	private readonly AccessTokenBuilderFactory _accessTokenBuilderFactory;
	private readonly AccessTokenBuilder _accessTokenBuilder;
	private readonly AccessToken _accessToken;

	public AddUserRoleFunctionalTests(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(User);
		_request = _requestBuilder.Build();

		_accessTokenBuilderFactory = new(BaseAccessTokenGenerator);
		_accessTokenBuilder = _accessTokenBuilderFactory.Create(User).WithAdminRole();
		_accessToken = _accessTokenBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupAddUserRoleAsync(User, CancellationToken);
		await base.InitializeAsync();
	}

	[Fact]
	public async Task AddAsync_ShouldReturnUnauthorizedStatusCode_WhenRequestIsUnauthorized()
	{
		// Act
		var response = await RoleApiClient.AddStatusCodeAsync(_request, CancellationToken);

		// Assert
		response.ShouldBeUnauthorized();
	}

	[Theory]
	[UserRolesEmptyData]
	public async Task AddAsync_ShouldHaveForbiddenStatusCode_WhenRoleIsInvalid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		var response = await RoleApiClient.AddStatusCodeAsync(_request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeForbidden();
	}

	[Theory]
	[UserIdTooShortData]
	[UserIdTooLongData]
	public async Task AddAsync_ShouldHaveBadRequestStatusCode_WhenIdIsInvalid(IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.AddStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[UserIdTooShortWithMessageData]
	[UserIdTooLongWithMessageData]
	public async Task AddAsync_ShouldHaveBadRequestProblemDetails_WhenIdIsInvalid(
		IStringTransformer transformer,
		IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.AddProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForId(request, messageTransformer);
	}

	[Theory]
	[UserRoleRoleEmptyData]
	public async Task AddAsync_ShouldHaveBadRequestStatusCode_WhenRoleIsInvalid(IEnumTransformer<Role> transformer)
	{
		// Arrange
		var request = _requestBuilder.WithRole(transformer).Build();

		// Act
		var response = await RoleApiClient.AddStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[UserRoleRoleEmptyWithMessageData]
	public async Task AddAsync_ShouldHaveBadRequestProblemDetails_WhenRoleIsInvalid(
		IEnumTransformer<Role> transformer,
		IEnumMessageTransformer<Role> messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithRole(transformer).Build();

		// Act
		var response = await RoleApiClient.AddProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForRole(request, messageTransformer);
	}

	[Fact]
	public async Task AddAsync_ShouldHaveNotFoundStatusCode_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Act
		var response = await RoleApiClient.AddStatusCodeAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeNotFound();
	}

	[Fact]
	public async Task AddAsync_ShouldHaveUserNotFoundProblemDetails_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Act
		var response = await RoleApiClient.AddProblemDetailsAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyUserNotFound(_request);
	}

	[Fact]
	public async Task AddAsync_ShouldHaveBadRequestStatusCode_WhenUserRoleAlreadyExists()
	{
		// Arrange
		await ServiceScope.AddAsync(UserRole, CancellationToken);

		// Act
		var response = await RoleApiClient.AddStatusCodeAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldHaveBadRequestStatusCode_WhenUserRoleAlreadyExistsAndIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		await ServiceScope.AddAsync(UserRole, CancellationToken);
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.AddStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Fact]
	public async Task AddAsync_ShouldHaveUserRoleAlreadyExistsProblemDetails_WhenUserRoleAlreadyExists()
	{
		// Arrange
		await ServiceScope.AddAsync(UserRole, CancellationToken);

		// Act
		var response = await RoleApiClient.AddProblemDetailsAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyUserRoleAlreadyExists(_request);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldHaveUserRoleAlreadyExistsProblemDetails_WhenUserRoleAlreadyExistsAndIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		await ServiceScope.AddAsync(UserRole, CancellationToken);
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.AddProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyUserRoleAlreadyExists(request);
	}

	[Fact]
	public async Task AddAsync_ShouldHaveCreatedStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await RoleApiClient.AddStatusCodeAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeCreated();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldHaveCreatedStatusCode_WhenRequestAndIdAreValid(IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.AddStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeCreated();
	}

	[Theory]
	[UserRolesAdminData]
	public async Task AddAsync_ShouldHaveCreatedStatusCode_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		var response = await RoleApiClient.AddStatusCodeAsync(_request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeCreated();
	}

	[Fact]
	public async Task AddAsync_ShouldReturnResponse_WhenRequestIsValid()
	{
		// Act
		var response = await RoleApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, userRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldReturnResponse_WhenRequestAndIdAreValid(IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.AddAsync(request, _accessToken, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, userRole);
	}

	[Theory]
	[UserRolesAdminData]
	public async Task AddAsync_ShouldReturnResponse_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		var response = await RoleApiClient.AddAsync(_request, accessToken, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, userRole);
	}

	[Fact]
	public async Task AddAsync_ShouldAddUserRole_WhenRequestIsValid()
	{
		// Act
		var response = await RoleApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		userRole.ShouldSatisfy(_request);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldAddUserRole_WhenRequestAndIdAreValid(IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.AddAsync(request, _accessToken, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		userRole.ShouldSatisfy(request);
	}

	[Theory]
	[UserRolesAdminData]
	public async Task AddAsync_ShouldAddUserRole_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		var response = await RoleApiClient.AddAsync(_request, accessToken, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		userRole.ShouldSatisfy(_request);
	}

	[Fact]
	public async Task AddAsync_ShouldPublishUserRoleAddedEvent_WhenRequestIsValid()
	{
		// Act
		var response = await RoleApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var eventRequest = await RoleEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_request, userRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishUserRoleAddedEvent_WhenRequestAndIdAreValid(IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.AddAsync(request, _accessToken, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var eventRequest = await RoleEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, userRole);
	}

	[Theory]
	[UserRolesAdminData]
	public async Task AddAsync_ShouldPublishUserRoleAddedEvent_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		var response = await RoleApiClient.AddAsync(_request, accessToken, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var eventRequest = await RoleEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_request, userRole);
	}

	[Fact]
	public async Task AddAsync_ShouldPublishUserRoleAddedNotification_WhenRequestIsValid()
	{
		// Act
		var response = await RoleApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var notificationRequest = await RoleNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_request, userRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishUserRoleAddedNotification_WhenRequestAndIdAreValid(IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.AddAsync(request, _accessToken, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var notificationRequest = await RoleNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, userRole);
	}

	[Theory]
	[UserRolesAdminData]
	public async Task AddAsync_ShouldPublishUserRoleAddedNotification_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		var response = await RoleApiClient.AddAsync(_request, accessToken, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var notificationRequest = await RoleNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_request, userRole);
	}
}
