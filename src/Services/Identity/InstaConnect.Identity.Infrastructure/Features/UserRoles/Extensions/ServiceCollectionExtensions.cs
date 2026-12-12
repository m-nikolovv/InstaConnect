using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Infrastructure.Features.UserRoles.Helpers.Repositories;
using InstaConnect.Identity.Infrastructure.Features.UserRoles.Models.Options;

namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		internal IServiceCollection AddUserRoleServices()
		{
			const string CollectionName = "user_roles";

			serviceCollection.AddImplementationsOf<IUserRolesSortTermer>(IdentityInfrastructureReference.Assembly);
			serviceCollection.AddImplementationsOf<IUserRoleIncluder>(IdentityInfrastructureReference.Assembly);

			serviceCollection.AddValidatedOptions<UserRoleCacheOptions>(UserRoleCacheOptions.SectionName);

			serviceCollection.AddCollection<UserRole, UserRoleId>(CollectionName);

			serviceCollection.AddScoped<IUserRoleCommandRepository, UserRoleCommandRepository>();

			serviceCollection.AddScoped<IUserRoleQueryRepository, UserRoleQueryRepository>();

			BsonClassMap.TryRegisterClassMap<UserRole>(cm =>
			{
				cm.MapIdMember(c => c.Id);

				cm.MapMember(c => c.Id);
				cm.MapDateTimeMember(c => c.CreatedAtUtc);

				cm.MapMemberWithoutSerialization(c => c.User);

				cm.MapCreator(c => new UserRole(
					c.Id,
					c.CreatedAtUtc));

				cm.IgnoreExtraElements();
			});

			return serviceCollection;
		}
	}
}
