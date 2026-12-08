using InstaConnect.Common.Tests.Features.DataAttributes.Claims.Base;

namespace InstaConnect.Common.Tests.Features.DataAttributes.Claims.Empty;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public abstract class EmptyApplicationClaimDataAttribute : ApplicationClaimDataAttribute
{
	protected EmptyApplicationClaimDataAttribute() : base(new EmptyApplicationClaimTransformer())
	{

	}
}
