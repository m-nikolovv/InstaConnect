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
		return await _fusionCache.GetOrDefaultAsync<T>(key.ToLowerCurrentCulture(), token: cancellationToken);
	}

	public async Task<ICollection<T>> GetRangeAsync<T>(IEnumerable<string> keys, CancellationToken cancellationToken)
	{
		var values = await Task.WhenAll(keys.Select(key => _fusionCache.GetOrDefaultAsync<T>(key.ToLowerCurrentCulture(), token: cancellationToken).AsTask()));

		return [.. values.OfType<T>()];
	}

	public async Task SetAsync<T>(string key, T value, TimeSpan expiration, IEnumerable<string> tags, CancellationToken cancellationToken)
	{
		await _fusionCache.SetAsync(key.ToLowerCurrentCulture(), value, expiration, tags.Select(tag => tag.ToLowerCurrentCulture()), cancellationToken);
	}

	public async Task SetAsync<T>(string key, T value, TimeSpan expiration, IEnumerable<string> tags, IEnumerable<string> parentTags, CancellationToken cancellationToken)
	{
		var lowerTags = tags.Select(tag => tag.ToLowerCurrentCulture()).ToList();
		var lowerParentTags = parentTags.Select(tag => tag.ToLowerCurrentCulture()).ToList();

		await _fusionCache.SetAsync(key.ToLowerCurrentCulture(), value, expiration, [.. lowerTags, .. lowerParentTags], cancellationToken);
		await _dependencyHandler.AddChildTagsAsync(
			lowerParentTags,
			lowerTags,
			expiration,
			cancellationToken);
	}

	public async Task RemoveByTagAsync(string tag, CancellationToken cancellationToken)
	{
		var descendantTags = await _dependencyHandler.GetDescendantTagsAsync([tag.ToLowerCurrentCulture()], cancellationToken);

		await _fusionCache.RemoveByTagAsync(descendantTags, token: cancellationToken);
	}

	public async Task RemoveByTagRangeAsync(IEnumerable<string> tags, CancellationToken cancellationToken)
	{
		var descendantTags = await _dependencyHandler.GetDescendantTagsAsync(tags.Select(tag => tag.ToLowerCurrentCulture()), cancellationToken);

		await _fusionCache.RemoveByTagAsync(descendantTags, token: cancellationToken);
	}
}
