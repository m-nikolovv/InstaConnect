using InstaConnect.Common.Domain.Features.DateTimes.Abstractions;
using InstaConnect.Common.Infrastructure.Features.Caches.Abstractions;
using InstaConnect.Common.Infrastructure.Features.Caches.Utilities;

using StackExchange.Redis;

namespace InstaConnect.Common.Infrastructure.Features.Caches.Helpers;

internal class CacheDependencyHandler : ICacheDependencyHandler
{
	private readonly IDatabase _database;
	private readonly IDateTimeProvider _dateTimeProvider;

	public CacheDependencyHandler(
		IDatabase database,
		IDateTimeProvider dateTimeProvider)
	{
		_database = database;
		_dateTimeProvider = dateTimeProvider;
	}

	public async Task AddChildTagsAsync(IEnumerable<string> parentTags, IEnumerable<string> tags, TimeSpan expiration, CancellationToken cancellationToken)
	{
		var now = _dateTimeProvider.GetUnixUtcNow();
		var expiresAt = _dateTimeProvider.GetUnixUtcNow((int)expiration.TotalSeconds);
		var childTags = tags.Select(p => new SortedSetEntry(p, expiresAt)).ToArray();
		var batch = _database.CreateBatch();
		var tasks = parentTags
			.Select(CacheUtilities.GetDependencyKey)
			.SelectMany<string, Task>(dependencyKey =>
			[
				batch.SortedSetAddAsync(dependencyKey, childTags, SortedSetWhen.GreaterThan),
				batch.SortedSetRemoveRangeByScoreAsync(dependencyKey, double.NegativeInfinity, now),
				batch.KeyExpireAsync(dependencyKey, expiration, ExpireWhen.HasNoExpiry),
				batch.KeyExpireAsync(dependencyKey, expiration, ExpireWhen.GreaterThanCurrentExpiry)
			])
			.ToList();

		batch.Execute();

		await Task.WhenAll(tasks).WaitAsync(cancellationToken);
	}

	public async Task<ICollection<string>> GetDescendantTagsAsync(IEnumerable<string> tags, CancellationToken cancellationToken)
	{
		var now = _dateTimeProvider.GetUnixUtcNow();
		var descendantTags = tags.ToHashSet();
		ICollection<string> pendingTags = [.. descendantTags];

		while (pendingTags.Count != 0)
		{
			var childTags = await Task
				.WhenAll(pendingTags.Select(p => _database.SortedSetRangeByScoreAsync(
					CacheUtilities.GetDependencyKey(p),
					now,
					double.PositiveInfinity,
					Exclude.Start)))
				.WaitAsync(cancellationToken);

			pendingTags = [.. childTags
				.SelectMany(p => p)
				.Select(p => p.ToString())
				.Where(p => !descendantTags.Contains(p))
				.Distinct()];

			descendantTags.UnionWith(pendingTags);
		}

		return descendantTags;
	}
}
