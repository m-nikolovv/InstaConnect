using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Identity.Application.Features.UserRoles.Commands.Delete;
using InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.Roles;

namespace InstaConnect.Identity.Application.Tests.Unit.Features.UserRoles.Handlers.Delete;

public class DeleteUserRoleCommandRequestValidatorUnitTests : BaseUserRoleApplicationCommandUnitTest
{
	private readonly DeleteUserRoleCommandRequestBuilderFactory _requestBuilderFactory;
	private readonly DeleteUserRoleCommandRequestBuilder _requestBuilder;
	private readonly DeleteUserRoleCommandRequest _request;

	private readonly DeleteUserRoleCommandRequestValidator _requestValidator;

	public DeleteUserRoleCommandRequestValidatorUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(UserRole);
		_request = _requestBuilder.Build();

		_requestValidator = new();
	}

	[Theory]
	[UserIdNullWithMessageData]
	[UserIdEmptyWithMessageData]
	[UserIdTooShortWithMessageData]
	[UserIdTooLongWithMessageData]
	public void TestValidate_ShouldHaveAnError_WhenIdIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithId(transformer).Build();

		// Act
		var response = _requestValidator.TestValidate(request);

		// Assert
		response.ShouldHaveValidationErrorForId(request, messageTransformer);
	}

	[Theory]
	[UserRoleRoleEmptyWithMessageData]
	public void TestValidate_ShouldHaveAnError_WhenRoleIsInvalid(
		IEnumTransformer<Role> transformer, IEnumMessageTransformer<Role> messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithRole(transformer).Build();

		// Act
		var response = _requestValidator.TestValidate(request);

		// Assert
		response.ShouldHaveValidationErrorForRole(request, messageTransformer);
	}

	[Fact]
	public void TestValidate_ShouldNotHaveAnyValidationErrors_WhenRequestIsValid()
	{
		// Act
		var response = _requestValidator.TestValidate(_request);

		// Assert
		response.ShouldNotHaveAnyValidationErrorProperties();
	}
}
