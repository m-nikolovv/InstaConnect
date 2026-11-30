using InstaConnect.Common.Tests.Features.Extensions;
using InstaConnect.Posts.Infrastructure.Features.Common.Extensions;
using InstaConnect.Posts.Infrastructure.Features.Common.Utilities;
using InstaConnect.Posts.Tests.Features.Common.Extensions;
using InstaConnect.Posts.Tests.Features.PostComments.Extensions;
using InstaConnect.Posts.Tests.Features.Posts.Extensions;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;

using Testcontainers.Kafka;
using Testcontainers.MongoDb;
using Testcontainers.Redis;

namespace InstaConnect.Posts.Tests.Features.Common.Utilities;

public class PostsWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
	private readonly KafkaContainer _kafkaContainer;
	private readonly RedisContainer _redisContainer;
	private readonly MongoDbContainer _mongoDbContainer;

	public PostsWebApplicationFactory()
	{
		_kafkaContainer = ContainerFactory.GetKafkaContainer();
		_redisContainer = ContainerFactory.GetRedisContainer();
		_mongoDbContainer = ContainerFactory.GetMongoDbContainer();
	}

	protected override void ConfigureWebHost(IWebHostBuilder builder)
	{
		builder.ConfigureTestServices(serviceCollection =>
		{
			serviceCollection.AddMockImageHandler();
			serviceCollection.AddPostMockSummarizer();
			serviceCollection.AddPostCommentMockSummarizer();
			serviceCollection.AddTestEventClient((context, kafkaConfigurator) => kafkaConfigurator.MapUserEventHandler(context, PostsEventHandlerUtilities.Prefix.GetTest()), PostsInfrastructureReference.Assembly);
		});

		builder.UpdateKafkaConfiguration(_kafkaContainer.GetBootstrapServers());
		builder.UpdateRedisConfiguration(_redisContainer.GetConnectionString());
		builder.UpdateMongoConfiguration(_mongoDbContainer.GetConnectionString());
		builder.UpdateAccessTokenConfiguration();
		builder.UpdateCloudinaryConfiguration();
		builder.UpdateAnthropicConfiguration();
		builder.UpdateOpenTelemetryConfiguration();
		builder.UpdateCorsConfiguration();
		builder.UpdateMainConfiguration();
		builder.UpdatePostConfiguration();
		builder.UpdatePostLikeConfiguration();
		builder.UpdatePostCommentConfiguration();
		builder.UpdatePostCommentLikeConfiguration();
	}

	public async Task InitializeAsync()
	{
		await _kafkaContainer.StartAsync();
		await _redisContainer.StartAsync();
		await _mongoDbContainer.StartAsync();
	}

	public new async Task DisposeAsync()
	{
		await _kafkaContainer.DisposeAsync().AsTask();
		await _redisContainer.DisposeAsync().AsTask();
		await _mongoDbContainer.DisposeAsync().AsTask();
	}
}
