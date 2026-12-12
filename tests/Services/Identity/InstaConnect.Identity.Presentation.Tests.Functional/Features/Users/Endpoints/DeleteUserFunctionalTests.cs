using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Tests.Features.DataAttributes.RoleCollections.Base;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.Users.Builders;
using InstaConnect.Identity.Tests.Features.Users.DataAttributes.Roles;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.Users.Endpoints;

public class DeleteUserFunctionalTests : BaseUserPresentationCommandFunctionalTest
{
	private readonly DeleteUserApiRequestBuilderFactory _requestBuilderFactory;
	private readonly DeleteUserApiRequestBuilder _requestBuilder;
	private readonly DeleteUserApiRequest _request;

	private readonly AccessTokenBuilderFactory _accessTokenBuilderFactory;
	private readonly AccessTokenBuilder _accessTokenBuilder;
	private readonly AccessToken _accessToken;

	public DeleteUserFunctionalTests(IdentityWebApplicationFactory webApplicationFactory)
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
		await ServiceScope.SetupDeleteUserAsync(
			User,
			UserRoles,
			RefreshTokens,
			ForgotPasswordTokens,
			EmailConfirmationTokens,
			CancellationToken);
		await ServiceScope.SetupDeleteUserCacheAsync(
			User,
			UserRoles,
			UserId,
			CancellationToken);
		await base.InitializeAsync();
	}

	[Fact]
	public async Task DeleteAsync_ShouldReturnUnauthorizedStatusCode_WhenRequestIsUnauthorized()
	{
		// Act
		var response = await ApiClient.DeleteStatusCodeAsync(_request, CancellationToken);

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
		var response = await ApiClient.DeleteStatusCodeAsync(_request, accessToken, CancellationToken);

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
		var response = await ApiClient.DeleteStatusCodeAsync(request, _accessToken, CancellationToken);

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
		var response = await ApiClient.DeleteProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForId(request, messageTransformer);
	}

	[Fact]
	public async Task DeleteAsync_ShouldHaveNotFoundStatusCode_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Act
		var response = await ApiClient.DeleteStatusCodeAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeNotFound();
	}

	[Fact]
	public async Task DeleteAsync_ShouldHaveUserNotFoundProblemDetails_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Act
		var response = await ApiClient.DeleteProblemDetailsAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyUserNotFound(_request);
	}

	[Fact]
	public async Task DeleteAsync_ShouldHaveNoContentStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await ApiClient.DeleteStatusCodeAsync(_request, _accessToken, CancellationToken);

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
		var response = await ApiClient.DeleteStatusCodeAsync(request, _accessToken, CancellationToken);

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
		var response = await ApiClient.DeleteStatusCodeAsync(_request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeNoContent();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteUser_WhenRequestIsValid()
	{
		// Act
		await ApiClient.DeleteAsync(_request, _accessToken, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(UserId, CancellationToken);

		// Assert
		user.ShouldBeNull();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteUser_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(request, _accessToken, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(UserId, CancellationToken);

		// Assert
		user.ShouldBeNull();
	}

	[Theory]
	[UserRolesAdminData]
	public async Task DeleteAsync_ShouldDeleteUser_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(_request, accessToken, CancellationToken);
		var deletedUser = await ServiceScope.GetByIdAsync(UserId, CancellationToken);

		// Assert
		deletedUser.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedUser_WhenRequestIsValid()
	{
		// Act
		await ApiClient.DeleteAsync(_request, _accessToken, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(UserId, UserId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedUser_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(request, _accessToken, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(UserId, UserId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserRolesAdminData]
	public async Task DeleteAsync_ShouldDeleteCachedUser_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(_request, accessToken, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(UserId, UserId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedUserUserRoles_WhenRequestIsValid()
	{
		// Act
		await ApiClient.DeleteAsync(_request, _accessToken, CancellationToken);
		var cachedUserUserRoles = await ServiceScope.GetCacheByIdRangeAsync(UserUserRoleIds, UserId, CancellationToken);

		// Assert
		cachedUserUserRoles.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteCachedUserUserRoles_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(request, _accessToken, CancellationToken);
		var cachedUserUserRoles = await ServiceScope.GetCacheByIdRangeAsync(UserUserRoleIds, UserId, CancellationToken);

		// Assert
		cachedUserUserRoles.ShouldBeEmpty();
	}

	[Theory]
	[UserRolesAdminData]
	public async Task DeleteAsync_ShouldDeleteCachedUserUserRoles_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(_request, accessToken, CancellationToken);
		var cachedUserUserRoles = await ServiceScope.GetCacheByIdRangeAsync(UserUserRoleIds, UserId, CancellationToken);

		// Assert
		cachedUserUserRoles.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteUserUserRoles_WhenRequestIsValid()
	{
		// Act
		await ApiClient.DeleteAsync(_request, _accessToken, CancellationToken);
		var userUserRoles = await ServiceScope.GetByIdRangeAsync(UserUserRoleIds, CancellationToken);

		// Assert
		userUserRoles.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteUserUserRoles_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(request, _accessToken, CancellationToken);
		var userUserRoles = await ServiceScope.GetByIdRangeAsync(UserUserRoleIds, CancellationToken);

		// Assert
		userUserRoles.ShouldBeEmpty();
	}

	[Theory]
	[UserRolesAdminData]
	public async Task DeleteAsync_ShouldDeleteUserUserRoles_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(_request, accessToken, CancellationToken);
		var userUserRoles = await ServiceScope.GetByIdRangeAsync(UserUserRoleIds, CancellationToken);

		// Assert
		userUserRoles.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteUserRefreshTokens_WhenRequestIsValid()
	{
		// Act
		await ApiClient.DeleteAsync(_request, _accessToken, CancellationToken);
		var userRefreshTokens = await ServiceScope.GetByIdRangeAsync(UserRefreshTokenIds, CancellationToken);

		// Assert
		userRefreshTokens.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteUserRefreshTokens_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(request, _accessToken, CancellationToken);
		var userRefreshTokens = await ServiceScope.GetByIdRangeAsync(UserRefreshTokenIds, CancellationToken);

		// Assert
		userRefreshTokens.ShouldBeEmpty();
	}

	[Theory]
	[UserRolesAdminData]
	public async Task DeleteAsync_ShouldDeleteUserRefreshTokens_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(_request, accessToken, CancellationToken);
		var userRefreshTokens = await ServiceScope.GetByIdRangeAsync(UserRefreshTokenIds, CancellationToken);

		// Assert
		userRefreshTokens.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteUserForgotPasswordTokens_WhenRequestIsValid()
	{
		// Act
		await ApiClient.DeleteAsync(_request, _accessToken, CancellationToken);
		var userForgotPasswordTokens = await ServiceScope.GetByIdRangeAsync(UserForgotPasswordTokenIds, CancellationToken);

		// Assert
		userForgotPasswordTokens.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteUserForgotPasswordTokens_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(request, _accessToken, CancellationToken);
		var userForgotPasswordTokens = await ServiceScope.GetByIdRangeAsync(UserForgotPasswordTokenIds, CancellationToken);

		// Assert
		userForgotPasswordTokens.ShouldBeEmpty();
	}

	[Theory]
	[UserRolesAdminData]
	public async Task DeleteAsync_ShouldDeleteUserForgotPasswordTokens_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(_request, accessToken, CancellationToken);
		var userForgotPasswordTokens = await ServiceScope.GetByIdRangeAsync(UserForgotPasswordTokenIds, CancellationToken);

		// Assert
		userForgotPasswordTokens.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteUserEmailConfirmationTokens_WhenRequestIsValid()
	{
		// Act
		await ApiClient.DeleteAsync(_request, _accessToken, CancellationToken);
		var userEmailConfirmationTokens = await ServiceScope.GetByIdRangeAsync(UserEmailConfirmationTokenIds, CancellationToken);

		// Assert
		userEmailConfirmationTokens.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldDeleteUserEmailConfirmationTokens_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(request, _accessToken, CancellationToken);
		var userEmailConfirmationTokens = await ServiceScope.GetByIdRangeAsync(UserEmailConfirmationTokenIds, CancellationToken);

		// Assert
		userEmailConfirmationTokens.ShouldBeEmpty();
	}

	[Theory]
	[UserRolesAdminData]
	public async Task DeleteAsync_ShouldDeleteUserEmailConfirmationTokens_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(_request, accessToken, CancellationToken);
		var userEmailConfirmationTokens = await ServiceScope.GetByIdRangeAsync(UserEmailConfirmationTokenIds, CancellationToken);

		// Assert
		userEmailConfirmationTokens.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldPublishUserDeletedEvent_WhenRequestIsValid()
	{
		// Act
		await ApiClient.DeleteAsync(_request, _accessToken, CancellationToken);
		var eventRequest = await EventClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_request, User);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldPublishUserDeletedEvent_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(request, _accessToken, CancellationToken);
		var eventRequest = await EventClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, User);
	}

	[Theory]
	[UserRolesAdminData]
	public async Task DeleteAsync_ShouldPublishUserDeletedEvent_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(_request, accessToken, CancellationToken);
		var eventRequest = await EventClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_request, User);
	}

	[Fact]
	public async Task DeleteAsync_ShouldPublishUserDeletedNotification_WhenRequestIsValid()
	{
		// Act
		await ApiClient.DeleteAsync(_request, _accessToken, CancellationToken);
		var notificationRequest = await NotificationClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_request, User);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task DeleteAsync_ShouldPublishUserDeletedNotification_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(request, _accessToken, CancellationToken);
		var notificationRequest = await NotificationClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, User);
	}

	[Theory]
	[UserRolesAdminData]
	public async Task DeleteAsync_ShouldPublishUserDeletedNotification_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		await ApiClient.DeleteAsync(_request, accessToken, CancellationToken);
		var notificationRequest = await NotificationClient.PublishedDeletedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_request, User);
	}
}
