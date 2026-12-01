namespace InstaConnect.Common.Infrastructure.Features.Caches.Abstractions;

public interface ICacheDependencyHandler
{
	public Task AddChildTagsAsync(IEnumerable<string> parentTags, IEnumerable<string> tags, TimeSpan expiration, CancellationToken cancellationToken);

	public Task<ICollection<string>> GetDescendantTagsAsync(IEnumerable<string> tags, CancellationToken cancellationToken);
}
