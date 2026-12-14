namespace InstaConnect.Common.Tests.Features.Abstractions;

public interface INotificationClient
{
	public INotificationClient On<TRequest>(string methodName) where TRequest : class;

	public Task<TRequest> PublishedAsync<TRequest>(CancellationToken cancellationToken) where TRequest : class;

	public Task StartAsync(CancellationToken cancellationToken);

	public Task StopAsync(CancellationToken cancellationToken);
}
