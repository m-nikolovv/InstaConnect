namespace InstaConnect.Identity.Domain.Features.Users.Abstractions;

public interface IUserIncludeDescriptorFactory
{
	public IdentityIncludeDescriptor CreateUserRoles();

	public IdentityIncludeDescriptor CreateRefreshTokens();

	public IdentityIncludeDescriptor CreateForgotPasswordTokens();

	public IdentityIncludeDescriptor CreateEmailConfirmationTokens();
}
