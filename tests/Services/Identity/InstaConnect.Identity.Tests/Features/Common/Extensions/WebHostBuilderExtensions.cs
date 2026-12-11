using InstaConnect.Identity.Infrastructure.Features.Common.Models.Options;
using InstaConnect.Identity.Presentation.Features.UserClaims.Models.Options;
using InstaConnect.Identity.Presentation.Features.Users.Models.Options;

using Microsoft.AspNetCore.Hosting;

namespace InstaConnect.Identity.Tests.Features.Common.Extensions;

public static class WebHostBuilderExtensions
{
	extension(IWebHostBuilder webHostBuilder)
	{
		public void UpdateAdminConfiguration()
		{
			webHostBuilder.UseSetting(
				AdminOptions.SectionName.ToSectionKey(nameof(AdminOptions.Email)),
				IdentityMockValues.AdminEmail);

			webHostBuilder.UseSetting(
				AdminOptions.SectionName.ToSectionKey(nameof(AdminOptions.Password)),
				IdentityMockValues.AdminPassword);
		}

		public void UpdateUserConfiguration()
		{
			webHostBuilder.UseSetting(
				UserHubOptions.SectionName.ToSectionKey(nameof(UserHubOptions.HubRoute)),
				IdentityMockValues.UserHubRoute);
		}

		public void UpdateUserClaimConfiguration()
		{
			webHostBuilder.UseSetting(
				UserClaimHubOptions.SectionName.ToSectionKey(nameof(UserClaimHubOptions.HubRoute)),
				IdentityMockValues.UserClaimHubRoute);
		}
	}
}
