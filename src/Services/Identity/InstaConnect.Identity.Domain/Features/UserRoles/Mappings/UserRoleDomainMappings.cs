using InstaConnect.Identity.Events.Features.UserRoles;

namespace InstaConnect.Identity.Domain.Features.UserRoles.Mappings;

internal class UserRoleDomainMappings : IRegister
{
	public void Register(TypeAdapterConfig config)
	{
		config.NewConfig<UserRole, UserRoleAddedEventRequest>()
			.ConstructUsing(src => new(src.Adapt<UserRoleEventRequest>(config)));

		config.NewConfig<UserRole, UserRoleDeletedEventRequest>()
			.ConstructUsing(src => new(src.Adapt<UserRoleEventRequest>(config)));

		config.NewConfig<UserRole, UserRoleEventRequest>()
			.ConstructUsing(src => new(
				src.Id.Id.Id,
				src.Id.Role.GetName(),
				src.User.Adapt<UserEventRequest>(config)!,
				src.CreatedAtUtc));

		config.NewConfig<UserRole, UserRoleNotificationRequest>()
			.ConstructUsing(src => new(
				src.Id.Id.Id,
				src.Id.Role.GetName(),
				src.User.Adapt<UserNotificationRequest>(config)!,
				src.CreatedAtUtc));

		config.NewConfig<UserRole, UserRoleAddedNotificationRequest>()
			.ConstructUsing(src => new(src.Adapt<UserRoleNotificationRequest>(config)));

		config.NewConfig<UserRole, UserRoleDeletedNotificationRequest>()
			.ConstructUsing(src => new(src.Adapt<UserRoleNotificationRequest>(config)));
	}
}
