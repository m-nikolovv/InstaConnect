using InstaConnect.Common.Infrastructure.Features.Events.Extensions;
using InstaConnect.Identity.Events.Features.UserRoles;

using MassTransit;

namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Extensions;

internal static class RiderRegistrationConfiguratorExtensions
{
	extension(IRiderRegistrationConfigurator riderConfigurator)
	{
		public IRiderRegistrationConfigurator MapUserRoleEventProducer()
		{
			riderConfigurator
				.MapEventProducer<UserRoleAddedEventRequest>(message => message.UserRole.GetKey())
				.MapEventProducer<UserRoleDeletedEventRequest>(message => message.UserRole.GetKey());

			return riderConfigurator;
		}
	}
}
