using InstaConnect.Identity.Domain.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Application.Features.UserRoles.Extensions;

internal static class RuleBuilderExtensions
{
	extension<T>(IRuleBuilder<T, int> ruleBuilder)
	{
		public IRuleBuilderOptions<T, int> UserRolePageMinValueWithMessage()
		{
			return ruleBuilder.MinValueWithMessage(UserRoleConfigurations.PageMinValue);
		}

		public IRuleBuilderOptions<T, int> UserRolePageMaxValueWithMessage()
		{
			return ruleBuilder.MaxValueWithMessage(UserRoleConfigurations.PageMaxValue);
		}

		public IRuleBuilderOptions<T, int> UserRolePageSizeMinValueWithMessage()
		{
			return ruleBuilder.MinValueWithMessage(UserRoleConfigurations.PageSizeMinValue);
		}

		public IRuleBuilderOptions<T, int> UserRolePageSizeMaxValueWithMessage()
		{
			return ruleBuilder.MaxValueWithMessage(UserRoleConfigurations.PageSizeMaxValue);
		}
	}
}
