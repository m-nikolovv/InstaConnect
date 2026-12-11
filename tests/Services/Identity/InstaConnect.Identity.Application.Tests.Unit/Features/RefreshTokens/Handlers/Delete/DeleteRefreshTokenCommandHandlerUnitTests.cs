using InstaConnect.Identity.Application.Features.RefreshTokens.Commands.Delete;

namespace InstaConnect.Identity.Application.Tests.Unit.Features.RefreshTokens.Handlers.Delete;

public class DeleteRefreshTokenCommandHandlerUnitTests : BaseRefreshTokenApplicationCommandUnitTest
{
	private readonly DeleteRefreshTokenCommandRequestBuilderFactory _requestBuilderFactory;
	private readonly DeleteRefreshTokenCommandRequestBuilder _requestBuilder;
	private readonly DeleteRefreshTokenCommandRequest _request;

	private readonly DeleteRefreshTokenCommandHandler _handler;

	public DeleteRefreshTokenCommandHandlerUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(RefreshToken);
		_request = _requestBuilder.Build();

		_handler = new(Mapper, Service);
	}

	[Fact]
	public async Task Handle_ShouldCallTheServiceDeleteAsync_WhenRequestIsValid()
	{
		// Act
		await _handler.Handle(_request, CancellationToken);

		// Assert
		await Service.ShouldHaveReceivedOneDeleteAsync(_request, CancellationToken);
	}
}
