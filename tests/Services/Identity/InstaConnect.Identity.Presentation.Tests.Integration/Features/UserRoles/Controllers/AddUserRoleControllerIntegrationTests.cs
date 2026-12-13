using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Builders;
using InstaConnect.Identity.Presentation.Tests.Integration.Features.UserRoles.Utilities;
using InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.Roles;

namespace InstaConnect.Identity.Presentation.Tests.Integration.Features.UserRoles.Controllers;

public class AddUserRoleControllerIntegrationTests : BaseUserRolePresentationCommandIntegrationTest
{
	private readonly AddUserRoleApiRequestBuilderFactory _requestBuilderFactory;
	private readonly AddUserRoleApiRequestBuilder _requestBuilder;
	private readonly AddUserRoleApiRequest _request;

	public AddUserRoleControllerIntegrationTests(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(User);
		_request = _requestBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupAddUserRoleAsync(Users, CancellationToken);
		await base.InitializeAsync();
	}

	[Theory]
	[UserIdNullWithMessageData]
	[UserIdEmptyWithMessageData]
	[UserIdTooShortWithMessageData]
	[UserIdTooLongWithMessageData]
	public async Task AddAsync_ShouldThrowValidationException_WhenIdIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Assert
		await Controller.ShouldThrowInvalidValidationExceptionForIdAsync(
			request, messageTransformer, CancellationToken);
	}

	[Theory]
	[UserRoleRoleEmptyWithMessageData]
	public async Task AddAsync_ShouldThrowValidationException_WhenRoleIsInvalid(
		IEnumTransformer<Role> transformer, IEnumMessageTransformer<Role> messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithRole(transformer).Build();

		// Assert
		await Controller.ShouldThrowInvalidValidationExceptionForRoleAsync(
			request, messageTransformer, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldThrowUserNotFoundException_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(User, CancellationToken);

		// Assert
		await Controller.ShouldThrowUserNotFoundExceptionAsync(_request, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldThrowUserRoleAlreadyExistsException_WhenUserRoleAlreadyExists()
	{
		// Arrange
		await ServiceScope.AddAsync(UserRole, CancellationToken);

		// Assert
		await Controller.ShouldThrowUserRoleAlreadyExistsExceptionAsync(_request, CancellationToken);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldThrowUserRoleAlreadyExistsException_WhenUserRoleAlreadyExistsAndIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		await ServiceScope.AddAsync(UserRole, CancellationToken);
		var request = _requestBuilder.WithId(transformer).Build();

		// Assert
		await Controller.ShouldThrowUserRoleAlreadyExistsExceptionAsync(request, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldReturnCreatedStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await Controller.AddAsync(_request, CancellationToken);

		// Assert
		response.ShouldBeActionResultWithCreatedStatusCode();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldReturnCreatedStatusCode_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);

		// Assert
		response.ShouldBeActionResultWithCreatedStatusCode();
	}

	[Fact]
	public async Task AddAsync_ShouldReturnResponse_WhenRequestIsValid()
	{
		// Act
		var response = await Controller.AddAsync(_request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, userRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldReturnResponse_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, userRole);
	}

	[Fact]
	public async Task AddAsync_ShouldAddUserRole_WhenRequestIsValid()
	{
		// Act
		var response = await Controller.AddAsync(_request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		userRole.ShouldSatisfy(_request);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldAddUserRole_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		userRole.ShouldSatisfy(request);
	}

	[Fact]
	public async Task AddAsync_ShouldPublishUserRoleAddedEvent_WhenRequestIsValid()
	{
		// Act
		var response = await Controller.AddAsync(_request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var eventRequest = await RoleEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_request, userRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishUserRoleAddedEvent_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var eventRequest = await RoleEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, userRole);
	}

	[Fact]
	public async Task AddAsync_ShouldPublishUserRoleAddedNotification_WhenRequestIsValid()
	{
		// Act
		var response = await Controller.AddAsync(_request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var notificationRequest = await RoleNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_request, userRole);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishUserRoleAddedNotification_WhenRequestAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = await Controller.AddAsync(request, CancellationToken);
		var userRole = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var notificationRequest = await RoleNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, userRole);
	}
}
