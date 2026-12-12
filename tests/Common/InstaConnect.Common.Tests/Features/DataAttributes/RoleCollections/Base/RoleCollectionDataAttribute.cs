namespace InstaConnect.Common.Tests.Features.DataAttributes.RoleCollections.Base;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public abstract class RoleCollectionDataAttribute : DataAttribute
{
	public IRoleCollectionTransformer Transformer { get; }

	protected RoleCollectionDataAttribute(IRoleCollectionTransformer transformer)
	{
		Transformer = transformer;
	}

	public override IEnumerable<object[]> GetData(MethodInfo testMethod)
	{
		yield return new object[] { Transformer };
	}
}
