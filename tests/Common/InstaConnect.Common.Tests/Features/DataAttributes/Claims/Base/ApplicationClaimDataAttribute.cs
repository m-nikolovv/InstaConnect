namespace InstaConnect.Common.Tests.Features.DataAttributes.Claims.Base;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public abstract class ApplicationClaimDataAttribute : DataAttribute
{
	public IApplicationClaimTransformer Transformer { get; }

	protected ApplicationClaimDataAttribute(IApplicationClaimTransformer transformer)
	{
		Transformer = transformer;
	}

	public override IEnumerable<object[]> GetData(MethodInfo testMethod)
	{
		yield return new object[] { Transformer };
	}
}
