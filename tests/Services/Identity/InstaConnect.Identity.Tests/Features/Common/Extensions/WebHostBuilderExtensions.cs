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
				UserOptions.SectionName.ToSectionKey(nameof(UserOptions.HubRoute)),
				IdentityMockValues.UserHubRoute);
		}

		public void UpdateUserClaimConfiguration()
		{
			webHostBuilder.UseSetting(
				UserClaimOptions.SectionName.ToSectionKey(nameof(UserClaimOptions.HubRoute)),
				IdentityMockValues.UserClaimHubRoute);
		}
	}
}
