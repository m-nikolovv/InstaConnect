using InstaConnect.Identity.Domain.Features.UserClaims.Models.Responses;
using InstaConnect.Identity.Tests.Features.UserClaims.Builders;

namespace InstaConnect.Identity.Tests.Features.ForgotPasswordTokens.Utilities;

public abstract class BaseForgotPasswordTokenTest : BaseIdentityTest
{
	protected ICollection<UserClaim> UserUserClaims { get; }
	protected UserClaimIdRangeBuilderFactory UserUserClaimIdRangeBuilderFactory { get; }
	protected UserClaimIdRangeBuilder UserUserClaimIdRangeBuilder { get; }
	protected ICollection<UserClaimId> UserUserClaimIds { get; }
	protected ICollection<UserClaimResponse> UserUserClaimResponses { get; }

	protected BaseForgotPasswordTokenTest(IPasswordHasher passwordHasher, bool isEmailConfirmed = true) : base(passwordHasher, isEmailConfirmed)
	{
		UserUserClaims = [.. User.UserClaims];
		UserUserClaimIdRangeBuilderFactory = new();
		UserUserClaimIdRangeBuilder = UserUserClaimIdRangeBuilderFactory.Create([.. UserUserClaims.Select(u => u.Id)]);
		UserUserClaimIds = UserUserClaimIdRangeBuilder.Build();
		UserUserClaimResponses = UserUserClaims.ToFullResponse();
	}
}
