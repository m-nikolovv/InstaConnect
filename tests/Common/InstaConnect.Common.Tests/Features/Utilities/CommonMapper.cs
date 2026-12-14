namespace InstaConnect.Common.Tests.Features.Utilities;

public static class CommonMapper
{
	extension<TEntityId>(IEnumerable<IEntityWithId<TEntityId>> entities)
		where TEntityId : IEntityId
	{
		public ICollection<TEntityId> Ids => [.. entities.Select(e => e.Id)];
	}
}
