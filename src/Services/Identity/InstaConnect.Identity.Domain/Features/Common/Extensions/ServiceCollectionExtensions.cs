using InstaConnect.Common.Domain.Features.Mappers.Extensions;
using InstaConnect.Common.Domain.Features.Validations.Extensions;
using InstaConnect.Identity.Domain.Features.EmailConfirmationTokens.Extensions;
using InstaConnect.Identity.Domain.Features.ForgotPasswordTokens.Extensions;
using InstaConnect.Identity.Domain.Features.RefreshTokens.Extensions;
using InstaConnect.Identity.Domain.Features.UserRoles.Extensions;
using InstaConnect.Identity.Domain.Features.Users.Extensions;

namespace InstaConnect.Identity.Domain.Features.Common.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddDomain()
		{
			serviceCollection
				.AddUserServices()
				.AddUserRolesServices()
				.AddRefreshTokenServices()
				.AddForgotPasswordTokenServices()
				.AddEmailConfirmationTokenServices();

			serviceCollection
				.AddMappers(IdentityDomainReference.Assembly, CommonDomainReference.Assembly)
				.AddValidations(IdentityDomainReference.Assembly, CommonDomainReference.Assembly)
				.AddServicesWithMatchingInterfaces(IdentityDomainReference.Assembly);

			return serviceCollection;
		}
	}
}
