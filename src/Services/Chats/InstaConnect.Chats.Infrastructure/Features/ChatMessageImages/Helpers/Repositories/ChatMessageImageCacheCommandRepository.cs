using InstaConnect.Chats.Domain.Features.ChatMessageImages.Abstractions;

namespace InstaConnect.Chats.Infrastructure.Features.ChatMessageImages.Helpers.Repositories;

internal class ChatMessageImageCacheCommandRepository : IChatMessageImageCommandRepository
{
	private readonly IChatMessageCacheHandler _messageCacheHandler;
	private readonly IChatMessageImageCommandRepository _repository;

	public ChatMessageImageCacheCommandRepository(
		IChatMessageCacheHandler messageCacheHandler,
		IChatMessageImageCommandRepository repository)
	{
		_repository = repository;
		_messageCacheHandler = messageCacheHandler;
	}

	public async Task<ChatMessageImage?> GetByIdAsync(
		ChatMessageImageId id,
		CancellationToken cancellationToken)
	{
		return await _repository.GetByIdAsync(id, cancellationToken);
	}

	public async Task<ICollection<ChatMessageImage>> GetByIdRangeAsync(
		IEnumerable<ChatMessageImageId> ids,
		CancellationToken cancellationToken)
	{
		return await _repository.GetByIdRangeAsync(ids, cancellationToken);
	}

	public async Task AddAsync(ChatMessageImage entity, CancellationToken cancellationToken)
	{
		await _repository.AddAsync(entity, cancellationToken);
		await _messageCacheHandler.DeleteAsync(entity.Id.Id, cancellationToken);
	}

	public async Task AddRangeAsync(IEnumerable<ChatMessageImage> entities, CancellationToken cancellationToken)
	{
		await _repository.AddRangeAsync(entities, cancellationToken);
		await _messageCacheHandler.DeleteRangeAsync(entities.Select(p => p.Id.Id), cancellationToken);
	}

	public async Task DeleteAsync(ChatMessageImage entity, CancellationToken cancellationToken)
	{
		await _repository.DeleteAsync(entity, cancellationToken);
		await _messageCacheHandler.DeleteAsync(entity.Id.Id, cancellationToken);
	}

	public async Task DeleteRangeAsync(IEnumerable<ChatMessageImage> entities, CancellationToken cancellationToken)
	{
		await _repository.DeleteRangeAsync(entities, cancellationToken);
		await _messageCacheHandler.DeleteRangeAsync(entities.Select(p => p.Id.Id), cancellationToken);
	}
}
