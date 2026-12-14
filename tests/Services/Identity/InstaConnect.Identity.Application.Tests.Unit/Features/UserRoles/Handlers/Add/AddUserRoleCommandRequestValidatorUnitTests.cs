using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Identity.Application.Features.UserRoles.Commands.Add;
using InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.Roles;

namespace InstaConnect.Identity.Application.Tests.Unit.Features.UserRoles.Handlers.Add;

public class AddUserRoleCommandRequestValidatorUnitTests : BaseUserRoleApplicationCommandUnitTest
{
	private readonly AddUserRoleCommandRequestBuilderFactory _requestBuilderFactory;
	private readonly AddUserRoleCommandRequestBuilder _requestBuilder;
	private readonly AddUserRoleCommandRequest _request;

	private readonly AddUserRoleCommandRequestValidator _requestValidator;

	public AddUserRoleCommandRequestValidatorUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(User);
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
