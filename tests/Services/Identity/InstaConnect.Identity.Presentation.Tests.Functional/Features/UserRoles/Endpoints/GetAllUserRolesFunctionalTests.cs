using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Tests.Features.DataAttributes.RoleCollections.Base;
using InstaConnect.Identity.Domain.Features.UserRoles.Models.Entities;
using InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Builders;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.UserRoles.Utilities;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.Users.Builders;
using InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.Page;
using InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.PageSize;
using InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.SortOrder;
using InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.SortTerm;
using InstaConnect.Identity.Tests.Features.Users.DataAttributes.Roles;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.UserRoles.Endpoints;

public class GetAllUserRolesFunctionalTests : BaseUserRolePresentationQueryFunctionalTest
{
	private readonly GetAllUserRolesApiRequestBuilderFactory _requestBuilderFactory;
	private readonly GetAllUserRolesApiRequestBuilder _requestBuilder;
	private readonly GetAllUserRolesApiRequest _request;

	private readonly AccessTokenBuilderFactory _accessTokenBuilderFactory;
	private readonly AccessTokenBuilder _accessTokenBuilder;
	private readonly AccessToken _accessToken;

	public GetAllUserRolesFunctionalTests(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(UserRole, UserId);
		_request = _requestBuilder.Build();

		_accessTokenBuilderFactory = new(BaseAccessTokenGenerator);
		_accessTokenBuilder = _accessTokenBuilderFactory.Create(User).WithAdminRole();
		_accessToken = _accessTokenBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupGetAllUserRolesAsync(
			Users,
			UserRoles,
			CancellationToken);
	}

	[Fact]
	public async Task GetAllAsync_ShouldReturnUnauthorizedStatusCode_WhenRequestIsUnauthorized()
	{
		// Act
		var response = await RoleApiClient.GetAllStatusCodeAsync(_request, CancellationToken);

		// Assert
		response.ShouldBeUnauthorized();
	}

	[Theory]
	[UserRolesEmptyData]
	public async Task GetAllAsync_ShouldHaveForbiddenStatusCode_WhenRoleIsInvalid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var request = _requestBuilder.WithCurrentId(user.Id).Build();
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllStatusCodeAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeForbidden();
	}

	[Theory]
	[UserIdTooShortData]
	[UserIdTooLongData]
	public async Task GetAllAsync_ShouldHaveBadRequestStatusCode_WhenIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[UserIdTooShortWithMessageData]
	[UserIdTooLongWithMessageData]
	public async Task GetAllAsync_ShouldHaveBadRequestProblemDetails_WhenIdIsInvalid(
		IStringTransformer transformer,
		IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForId(request, messageTransformer);
	}

	[Theory]
	[UserIdTooLongData]
	public async Task GetAllAsync_ShouldHaveBadRequestStatusCode_WhenCurrentIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCurrentId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllStatusCodeAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[UserIdTooLongWithMessageData]
	public async Task GetAllAsync_ShouldHaveBadRequestProblemDetails_WhenCurrentIdIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithCurrentId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllProblemDetailsAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForCurrentId(request, messageTransformer);
	}

	[Theory]
	[UserRolesSortOrderEmptyData]
	public async Task GetAllAsync_ShouldHaveBadRequestStatusCode_WhenSortOrderIsInvalid(
		IEnumTransformer<CommonSortOrder> transformer)
	{
		// Arrange
		var request = _requestBuilder.WithSortOrder(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[UserRolesSortOrderEmptyWithMessageData]
	public async Task GetAllAsync_ShouldHaveBadRequestProblemDetails_WhenSortOrderIsInvalid(
		IEnumTransformer<CommonSortOrder> transformer, IEnumMessageTransformer<CommonSortOrder> messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithSortOrder(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForSortOrder(request, messageTransformer);
	}

	[Theory]
	[UserRolesSortTermEmptyData]
	public async Task GetAllAsync_ShouldHaveBadRequestStatusCode_WhenSortTermIsInvalid(
		IEnumTransformer<UserRolesSortTerm> transformer)
	{
		// Arrange
		var request = _requestBuilder.WithSortTerm(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[UserRolesSortTermEmptyWithMessageData]
	public async Task GetAllAsync_ShouldHaveBadRequestProblemDetails_WhenSortTermIsInvalid(
		IEnumTransformer<UserRolesSortTerm> transformer, IEnumMessageTransformer<UserRolesSortTerm> messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithSortTerm(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForSortTerm(request, messageTransformer);
	}

	[Theory]
	[UserRolePageTooSmallData]
	[UserRolePageTooLargeData]
	public async Task GetAllAsync_ShouldHaveBadRequestStatusCode_WhenPageIsInvalid(
		IIntTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithPage(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[UserRolePageTooSmallWithMessageData]
	[UserRolePageTooLargeWithMessageData]
	public async Task GetAllAsync_ShouldHaveBadRequestProblemDetails_WhenPageIsInvalid(
		IIntTransformer transformer, IIntMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithPage(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForPage(request, messageTransformer);
	}

	[Theory]
	[UserRolePageSizeTooSmallData]
	[UserRolePageSizeTooLargeData]
	public async Task GetAllAsync_ShouldHaveBadRequestStatusCode_WhenPageSizeIsInvalid(
		IIntTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithPageSize(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[UserRolePageSizeTooSmallWithMessageData]
	[UserRolePageSizeTooLargeWithMessageData]
	public async Task GetAllAsync_ShouldHaveBadRequestProblemDetails_WhenPageSizeIsInvalid(
		IIntTransformer transformer, IIntMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithPageSize(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForPageSize(request, messageTransformer);
	}

	[Fact]
	public async Task GetAllAsync_ShouldHaveNotFoundStatusCode_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Act
		var response = await RoleApiClient.GetAllStatusCodeAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeNotFound();
	}

	[Fact]
	public async Task GetAllAsync_ShouldHaveUserNotFoundProblemDetails_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Act
		var response = await RoleApiClient.GetAllProblemDetailsAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyUserNotFound(_request);
	}

	[Fact]
	public async Task GetAllAsync_ShouldHaveOkStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await RoleApiClient.GetAllStatusCodeAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetAllAsync_ShouldHaveOkStatusCode_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Theory]
	[UserIdEmptyData]
	[UserIdDifferentCaseData]
	public async Task GetAllAsync_ShouldHaveOkStatusCode_WhenRequestAndCurrentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCurrentId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllStatusCodeAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Theory]
	[UserRolesSortOrderAscendingData]
	[UserRolesSortOrderDescendingData]
	public async Task GetAllAsync_ShouldHaveOkStatusCode_WhenRequestAndSortOrderAreValid(
		IEnumTransformer<CommonSortOrder> transformer)
	{
		// Arrange
		var request = _requestBuilder.WithSortOrder(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Theory]
	[UserRolesSortTermCreatedAtData]
	public async Task GetAllAsync_ShouldHaveOkStatusCode_WhenRequestAndSortTermAreValid(
		IEnumTransformer<UserRolesSortTerm> transformer)
	{
		// Arrange
		var request = _requestBuilder.WithSortTerm(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Theory]
	[UserRolesAdminData]
	public async Task GetAllAsync_ShouldHaveOkStatusCode_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var request = _requestBuilder.WithCurrentId(user.Id).Build();
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllStatusCodeAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Fact]
	public async Task GetAllAsync_ShouldReturnResponse_WhenRequestIsValid()
	{
		// Act
		var response = await RoleApiClient.GetAllAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, User, UserRoles);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetAllAsync_ShouldReturnResponse_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, User, UserRoles);
	}

	[Theory]
	[UserIdEmptyData]
	[UserIdDifferentCaseData]
	public async Task GetAllAsync_ShouldReturnResponse_WhenRequestAndCurrentIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCurrentId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, User, UserRoles);
	}

	[Theory]
	[UserRolesSortOrderWithAscendingTermData]
	[UserRolesSortOrderWithDescendingTermData]
	public async Task GetAllAsync_ShouldReturnResponse_WhenRequestAndSortOrderAreValid(
		IEnumTransformer<CommonSortOrder> transformer, ISortEnumTermTransformer<UserRole> termTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithSortOrder(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, User, UserRoles, termTransformer);
	}

	[Theory]
	[UserRolesSortTermWithCreatedAtTermData]
	public async Task GetAllAsync_ShouldReturnResponse_WhenRequestAndSortTermAreValid(
		IEnumTransformer<UserRolesSortTerm> transformer, ISortEnumTermTransformer<UserRole> termTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithSortTerm(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, User, UserRoles, termTransformer);
	}

	[Theory]
	[UserRolesAdminData]
	public async Task GetAllAsync_ShouldReturnResponse_WhenRoleIsValid(
		IRoleCollectionTransformer transformer)
	{
		// Arrange
		var user = UserBuilderFactory.Create(User.PasswordHash).Build();
		await ServiceScope.AddAsync(user, CancellationToken);
		var request = _requestBuilder.WithCurrentId(user.Id).Build();
		var accessToken = _accessTokenBuilderFactory.Create(user).WithRoles(transformer).Build();

		// Act
		var response = await RoleApiClient.GetAllAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, User, UserRoles);
	}
}
