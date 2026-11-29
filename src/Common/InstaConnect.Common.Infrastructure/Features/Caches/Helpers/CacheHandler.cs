using InstaConnect.Common.Infrastructure.Features.Caches.Abstractions;

using ZiggyCreatures.Caching.Fusion;

namespace InstaConnect.Common.Infrastructure.Features.Caches.Helpers;

internal class CacheHandler : ICacheHandler
{
	private readonly IFusionCache _fusionCache;
	private readonly ICacheDependencyHandler _dependencyHandler;

	public CacheHandler(
		IFusionCache fusionCache,
		ICacheDependencyHandler dependencyHandler)
	{
		_fusionCache = fusionCache;
		_dependencyHandler = dependencyHandler;
	}

	public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken)
	{
		return await _fusionCache.GetOrDefaultAsync<T>(key, token: cancellationToken);
	}

	public async Task<ICollection<T>> GetRangeAsync<T>(IEnumerable<string> keys, CancellationToken cancellationToken)
	{
		var values = await Task.WhenAll(keys.Select(key => _fusionCache.GetOrDefaultAsync<T>(key, token: cancellationToken).AsTask()));

		return [.. values.OfType<T>()];
	}

	public async Task SetAsync<T>(string key, T value, TimeSpan expiration, IEnumerable<string> tags, CancellationToken cancellationToken)
	{
		await _fusionCache.SetAsync(key, value, expiration, tags, cancellationToken);
	}

	public async Task SetAsync<T>(string key, T value, TimeSpan expiration, IEnumerable<string> tags, IEnumerable<string> parentTags, CancellationToken cancellationToken)
	{
		await _fusionCache.SetAsync(key, value, expiration, [.. tags, .. parentTags], cancellationToken);
		await _dependencyHandler.AddChildTagsAsync(
			parentTags,
			tags,
			expiration,
			cancellationToken);
	}

	public async Task RemoveByTagAsync(string tag, CancellationToken cancellationToken)
	{
		var descendantTags = await _dependencyHandler.GetDescendantTagsAsync([tag], cancellationToken);

		await _fusionCache.RemoveByTagAsync(descendantTags, token: cancellationToken);
	}

	public async Task RemoveByTagRangeAsync(IEnumerable<string> tags, CancellationToken cancellationToken)
	{
		var descendantTags = await _dependencyHandler.GetDescendantTagsAsync(tags, cancellationToken);

		await _fusionCache.RemoveByTagAsync(descendantTags, token: cancellationToken);
	}
}
