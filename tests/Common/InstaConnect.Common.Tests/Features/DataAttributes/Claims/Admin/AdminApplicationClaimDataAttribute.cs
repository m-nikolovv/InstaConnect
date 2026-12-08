using InstaConnect.Common.Tests.Features.DataAttributes.Claims.Base;

namespace InstaConnect.Common.Tests.Features.DataAttributes.Claims.Admin;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public abstract class AdminApplicationClaimDataAttribute : ApplicationClaimDataAttribute
{
	protected AdminApplicationClaimDataAttribute() : base(new AdminApplicationClaimTransformer())
	{

	}
}
