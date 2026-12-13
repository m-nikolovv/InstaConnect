using InstaConnect.Chats.Presentation.Tests.Features.ChatMessages.Utilities;
using InstaConnect.Chats.Presentation.Tests.Features.Chats.Utilities;
using InstaConnect.Chats.Presentation.Tests.Functional.Features.Users.Builders;
using InstaConnect.Chats.Tests.Features.ChatMessages.DataAttributes.Content;
using InstaConnect.Chats.Tests.Features.ChatMessages.DataAttributes.Images;
using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Tests.Features.DataAttributes.FormFileCollections.Base;

namespace InstaConnect.Chats.Presentation.Tests.Functional.Features.ChatMessages.Endpoints;

public class AddChatMessageFunctionalTests : BaseChatMessagePresentationCommandFunctionalTest
{
	private readonly AddChatMessageApiRequestBuilderFactory _requestBuilderFactory;
	private readonly AddChatMessageApiRequestBuilder _requestBuilder;
	private readonly AddChatMessageApiRequest _request;

	private readonly AddChatMessageApiRequestBuilder _invertedRequestBuilder;
	private readonly AddChatMessageApiRequest _invertedRequest;

	private readonly AccessTokenBuilderFactory _accessTokenBuilderFactory;
	private readonly AccessTokenBuilder _accessTokenBuilder;
	private readonly AccessToken _accessToken;

	public AddChatMessageFunctionalTests(ChatsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(Chat);
		_request = _requestBuilder.Build();

		_invertedRequestBuilder = _requestBuilderFactory.Create(Chat).WithParticipantOneId(ParticipantTwoId).WithParticipantTwoId(ParticipantOneId);
		_invertedRequest = _invertedRequestBuilder.Build();

		_accessTokenBuilderFactory = new(BaseAccessTokenGenerator);
		_accessTokenBuilder = _accessTokenBuilderFactory.Create(ParticipantOne);
		_accessToken = _accessTokenBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupAddChatMessageAsync(
			ParticipantOne,
			ParticipantTwo,
			Chat,
			CancellationToken);
		await ServiceScope.SetupAddChatMessageCacheAsync(
			Chat,
			ChatMessages,
			ParticipantOneId,
			CancellationToken);
		await base.InitializeAsync();
	}

	[Fact]
	public async Task AddAsync_ShouldReturnUnauthorizedStatusCode_WhenRequestIsUnauthorized()
	{
		// Act
		var response = await ApiClient.AddStatusCodeAsync(_request, CancellationToken);

		// Assert
		response.ShouldBeUnauthorized();
	}

	[Theory]
	[UserIdEmptyData]
	[UserIdTooShortData]
	[UserIdTooLongData]
	public async Task AddAsync_ShouldHaveBadRequestStatusCode_WhenParticipantOneIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantOneId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.AddStatusCodeAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[UserIdEmptyWithMessageData]
	[UserIdTooShortWithMessageData]
	[UserIdTooLongWithMessageData]
	public async Task AddAsync_ShouldHaveBadRequestProblemDetails_WhenParticipantOneIdIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantOneId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.AddProblemDetailsAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForParticipantOneId(request, messageTransformer);
	}

	[Theory]
	[UserIdTooShortData]
	[UserIdTooLongData]
	public async Task AddAsync_ShouldHaveBadRequestStatusCode_WhenParticipantTwoIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantTwoId(transformer).Build();

		// Act
		var response = await ApiClient.AddStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[UserIdTooShortWithMessageData]
	[UserIdTooLongWithMessageData]
	public async Task AddAsync_ShouldHaveBadRequestProblemDetails_WhenParticipantTwoIdIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantTwoId(transformer).Build();

		// Act
		var response = await ApiClient.AddProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForParticipantTwoId(request, messageTransformer);
	}

	[Theory]
	[ChatMessageContentNullData]
	[ChatMessageContentEmptyData]
	[ChatMessageContentTooShortData]
	[ChatMessageContentTooLongData]
	public async Task AddAsync_ShouldHaveBadRequestStatusCode_WhenContentIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithContent(transformer).Build();

		// Act
		var response = await ApiClient.AddStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[ChatMessageContentNullWithMessageData]
	[ChatMessageContentEmptyWithMessageData]
	[ChatMessageContentTooShortWithMessageData]
	[ChatMessageContentTooLongWithMessageData]
	public async Task AddAsync_ShouldHaveBadRequestProblemDetails_WhenContentIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithContent(transformer).Build();

		// Act
		var response = await ApiClient.AddProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForContent(request, messageTransformer);
	}

	[Theory]
	[ChatMessageImagesTooManyData]
	[ChatMessageImagesTooLargeData]
	[ChatMessageImagesInvalidContentTypeData]
	public async Task AddAsync_ShouldHaveBadRequestStatusCode_WhenImagesAreInvalid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		var response = await ApiClient.AddStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[ChatMessageImagesTooManyWithMessageData]
	[ChatMessageImagesTooLargeWithMessageData]
	[ChatMessageImagesInvalidContentTypeWithMessageData]
	public async Task AddAsync_ShouldHaveBadRequestProblemDetails_WhenImagesAreInvalid(
		IFormFileCollectionTransformer transformer, IFormFileCollectionMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		var response = await ApiClient.AddProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForImages(request, messageTransformer);
	}

	[Fact]
	public async Task AddAsync_ShouldHaveNotFoundStatusCode_WhenChatNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(Chat, CancellationToken);

		// Act
		var response = await ApiClient.AddStatusCodeAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeNotFound();
	}

	[Fact]
	public async Task AddAsync_ShouldHaveChatNotFoundProblemDetails_WhenChatNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(Chat, CancellationToken);

		// Act
		var response = await ApiClient.AddProblemDetailsAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyChatNotFound(_request);
	}

	[Fact]
	public async Task AddAsync_ShouldHaveCreatedStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await ApiClient.AddStatusCodeAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeCreated();
	}

	[Fact]
	public async Task AddAsync_ShouldHaveInvertedCreatedStatusCode_WhenRequestIsValid()
	{
		// Arrange
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.AddStatusCodeAsync(_invertedRequest, accessToken, CancellationToken);

		// Assert
		response.ShouldBeCreated();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldHaveCreatedStatusCode_WhenRequestAndParticipantOneIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantOneId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.AddStatusCodeAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeCreated();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldHaveInvertedCreatedStatusCode_WhenRequestAndParticipantOneIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _invertedRequestBuilder.WithParticipantOneId(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).WithId(transformer).Build();

		// Act
		var response = await ApiClient.AddStatusCodeAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeCreated();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldHaveCreatedStatusCode_WhenRequestAndParticipantTwoIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantTwoId(transformer).Build();

		// Act
		var response = await ApiClient.AddStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeCreated();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldHaveInvertedCreatedStatusCode_WhenRequestAndParticipantTwoIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var invertedRequest = _invertedRequestBuilder.WithParticipantTwoId(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.AddStatusCodeAsync(invertedRequest, accessToken, CancellationToken);

		// Assert
		response.ShouldBeCreated();
	}

	[Theory]
	[ChatMessageImagesEmptyData]
	[ChatMessageImagesJpegData]
	[ChatMessageImagesPngData]
	[ChatMessageImagesWebpData]
	[ChatMessageImagesJpegDifferentCaseData]
	[ChatMessageImagesPngDifferentCaseData]
	[ChatMessageImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldHaveCreatedStatusCode_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		var response = await ApiClient.AddStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeCreated();
	}

	[Theory]
	[ChatMessageImagesEmptyData]
	[ChatMessageImagesJpegData]
	[ChatMessageImagesPngData]
	[ChatMessageImagesWebpData]
	[ChatMessageImagesJpegDifferentCaseData]
	[ChatMessageImagesPngDifferentCaseData]
	[ChatMessageImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldHaveInvertedCreatedStatusCode_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var invertedRequest = _invertedRequestBuilder.WithImages(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.AddStatusCodeAsync(invertedRequest, accessToken, CancellationToken);

		// Assert
		response.ShouldBeCreated();
	}

	[Fact]
	public async Task AddAsync_ShouldReturnResponse_WhenRequestIsValid()
	{
		// Act
		var response = await ApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, chatMessage);
	}

	[Fact]
	public async Task AddAsync_ShouldReturnInvertedResponse_WhenRequestIsValid()
	{
		// Arrange
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.AddAsync(_invertedRequest, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(_invertedRequest, chatMessage);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldReturnResponse_WhenRequestAndParticipantOneIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantOneId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, chatMessage);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldReturnInvertedResponse_WhenRequestAndParticipantOneIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _invertedRequestBuilder.WithParticipantOneId(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).WithId(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, chatMessage);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldReturnResponse_WhenRequestAndParticipantTwoIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantTwoId(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, _accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, chatMessage);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldReturnInvertedResponse_WhenRequestAndParticipantTwoIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var invertedRequest = _invertedRequestBuilder.WithParticipantTwoId(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.AddAsync(invertedRequest, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(invertedRequest, chatMessage);
	}

	[Theory]
	[ChatMessageImagesEmptyData]
	[ChatMessageImagesJpegData]
	[ChatMessageImagesPngData]
	[ChatMessageImagesWebpData]
	[ChatMessageImagesJpegDifferentCaseData]
	[ChatMessageImagesPngDifferentCaseData]
	[ChatMessageImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldReturnResponse_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, _accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, chatMessage);
	}

	[Theory]
	[ChatMessageImagesEmptyData]
	[ChatMessageImagesJpegData]
	[ChatMessageImagesPngData]
	[ChatMessageImagesWebpData]
	[ChatMessageImagesJpegDifferentCaseData]
	[ChatMessageImagesPngDifferentCaseData]
	[ChatMessageImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldReturnInvertedResponse_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var invertedRequest = _invertedRequestBuilder.WithImages(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.AddAsync(invertedRequest, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(invertedRequest, chatMessage);
	}

	[Fact]
	public async Task AddAsync_ShouldAddChatMessage_WhenRequestIsValid()
	{
		// Act
		var response = await ApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		chatMessage.ShouldSatisfy(_request);
	}

	[Fact]
	public async Task AddAsync_ShouldAddInvertedChatMessage_WhenRequestIsValid()
	{
		// Arrange
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.AddAsync(_invertedRequest, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		chatMessage.ShouldSatisfyInverted(_invertedRequest);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldAddChatMessage_WhenRequestAndParticipantOneIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantOneId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		chatMessage.ShouldSatisfy(request);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldAddInvertedChatMessage_WhenRequestAndParticipantOneIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _invertedRequestBuilder.WithParticipantOneId(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).WithId(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		chatMessage.ShouldSatisfyInverted(request);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldAddChatMessage_WhenRequestAndParticipantTwoIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantTwoId(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, _accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		chatMessage.ShouldSatisfy(request);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldAddInvertedChatMessage_WhenRequestAndParticipantTwoIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var invertedRequest = _invertedRequestBuilder.WithParticipantTwoId(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.AddAsync(invertedRequest, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		chatMessage.ShouldSatisfyInverted(invertedRequest);
	}

	[Theory]
	[ChatMessageImagesEmptyData]
	[ChatMessageImagesJpegData]
	[ChatMessageImagesPngData]
	[ChatMessageImagesWebpData]
	[ChatMessageImagesJpegDifferentCaseData]
	[ChatMessageImagesPngDifferentCaseData]
	[ChatMessageImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldAddChatMessage_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, _accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		chatMessage.ShouldSatisfy(request);
	}

	[Theory]
	[ChatMessageImagesEmptyData]
	[ChatMessageImagesJpegData]
	[ChatMessageImagesPngData]
	[ChatMessageImagesWebpData]
	[ChatMessageImagesJpegDifferentCaseData]
	[ChatMessageImagesPngDifferentCaseData]
	[ChatMessageImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldAddInvertedChatMessage_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var invertedRequest = _invertedRequestBuilder.WithImages(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.AddAsync(invertedRequest, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		chatMessage.ShouldSatisfyInverted(invertedRequest);
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedChat_WhenRequestIsValid()
	{
		// Act
		await ApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var cachedChat = await ServiceScope.GetCacheByIdAsync(ChatId, ParticipantOneId, CancellationToken);

		// Assert
		cachedChat.ShouldBeNull();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedChat_WhenRequestAndParticipantOneIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantOneId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		await ApiClient.AddAsync(request, accessToken, CancellationToken);
		var cachedChat = await ServiceScope.GetCacheByIdAsync(ChatId, ParticipantOneId, CancellationToken);

		// Assert
		cachedChat.ShouldBeNull();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedChat_WhenRequestAndParticipantTwoIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantTwoId(transformer).Build();

		// Act
		await ApiClient.AddAsync(request, _accessToken, CancellationToken);
		var cachedChat = await ServiceScope.GetCacheByIdAsync(ChatId, ParticipantOneId, CancellationToken);

		// Assert
		cachedChat.ShouldBeNull();
	}

	[Theory]
	[ChatMessageImagesEmptyData]
	[ChatMessageImagesJpegData]
	[ChatMessageImagesPngData]
	[ChatMessageImagesWebpData]
	[ChatMessageImagesJpegDifferentCaseData]
	[ChatMessageImagesPngDifferentCaseData]
	[ChatMessageImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedChat_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		await ApiClient.AddAsync(request, _accessToken, CancellationToken);
		var cachedChat = await ServiceScope.GetCacheByIdAsync(ChatId, ParticipantOneId, CancellationToken);

		// Assert
		cachedChat.ShouldBeNull();
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedChatChatMessages_WhenRequestIsValid()
	{
		// Act
		await ApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var cachedChatChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ChatChatMessageIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedChatChatMessages.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedChatChatMessages_WhenRequestAndParticipantOneIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantOneId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		await ApiClient.AddAsync(request, accessToken, CancellationToken);
		var cachedChatChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ChatChatMessageIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedChatChatMessages.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedChatChatMessages_WhenRequestAndParticipantTwoIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantTwoId(transformer).Build();

		// Act
		await ApiClient.AddAsync(request, _accessToken, CancellationToken);
		var cachedChatChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ChatChatMessageIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedChatChatMessages.ShouldBeEmpty();
	}

	[Theory]
	[ChatMessageImagesEmptyData]
	[ChatMessageImagesJpegData]
	[ChatMessageImagesPngData]
	[ChatMessageImagesWebpData]
	[ChatMessageImagesJpegDifferentCaseData]
	[ChatMessageImagesPngDifferentCaseData]
	[ChatMessageImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldDeleteCachedChatChatMessages_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		await ApiClient.AddAsync(request, _accessToken, CancellationToken);
		var cachedChatChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ChatChatMessageIds, ParticipantOneId, CancellationToken);

		// Assert
		cachedChatChatMessages.ShouldBeEmpty();
	}

	[Fact]
	public async Task AddAsync_ShouldPublishChatMessageAddedEvent_WhenRequestIsValid()
	{
		// Act
		var response = await ApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var eventRequest = await MessageEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(_request, chatMessage);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishChatMessageAddedEvent_WhenRequestAndParticipantOneIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantOneId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var eventRequest = await MessageEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, chatMessage);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishChatMessageAddedEvent_WhenRequestAndParticipantTwoIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantTwoId(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, _accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var eventRequest = await MessageEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, chatMessage);
	}

	[Theory]
	[ChatMessageImagesEmptyData]
	[ChatMessageImagesJpegData]
	[ChatMessageImagesPngData]
	[ChatMessageImagesWebpData]
	[ChatMessageImagesJpegDifferentCaseData]
	[ChatMessageImagesPngDifferentCaseData]
	[ChatMessageImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldPublishChatMessageAddedEvent_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, _accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var eventRequest = await MessageEventClient.PublishedAddedAsync(CancellationToken);

		// Assert
		eventRequest.ShouldSatisfy(request, chatMessage);
	}

	[Fact]
	public async Task AddAsync_ShouldPublishChatMessageAddedNotification_WhenRequestIsValid()
	{
		// Act
		var response = await ApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var notificationRequest = await MessageNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(_request, chatMessage);
	}

	[Fact]
	public async Task AddAsync_ShouldPublishInvertedChatMessageAddedNotification_WhenRequestIsValid()
	{
		// Arrange
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.AddAsync(_invertedRequest, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var notificationRequest = await MessageNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfyInverted(_invertedRequest, chatMessage);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishChatMessageAddedNotification_WhenRequestAndParticipantOneIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantOneId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var notificationRequest = await MessageNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, chatMessage);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishInvertedChatMessageAddedNotification_WhenRequestAndParticipantOneIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _invertedRequestBuilder.WithParticipantOneId(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).WithId(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var notificationRequest = await MessageNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfyInverted(request, chatMessage);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishChatMessageAddedNotification_WhenRequestAndParticipantTwoIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantTwoId(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, _accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var notificationRequest = await MessageNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, chatMessage);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldPublishInvertedChatMessageAddedNotification_WhenRequestAndParticipantTwoIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var invertedRequest = _invertedRequestBuilder.WithParticipantTwoId(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.AddAsync(invertedRequest, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var notificationRequest = await MessageNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfyInverted(invertedRequest, chatMessage);
	}

	[Theory]
	[ChatMessageImagesEmptyData]
	[ChatMessageImagesJpegData]
	[ChatMessageImagesPngData]
	[ChatMessageImagesWebpData]
	[ChatMessageImagesJpegDifferentCaseData]
	[ChatMessageImagesPngDifferentCaseData]
	[ChatMessageImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldPublishChatMessageAddedNotification_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, _accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var notificationRequest = await MessageNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfy(request, chatMessage);
	}

	[Theory]
	[ChatMessageImagesEmptyData]
	[ChatMessageImagesJpegData]
	[ChatMessageImagesPngData]
	[ChatMessageImagesWebpData]
	[ChatMessageImagesJpegDifferentCaseData]
	[ChatMessageImagesPngDifferentCaseData]
	[ChatMessageImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldPublishInvertedChatMessageAddedNotification_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var invertedRequest = _invertedRequestBuilder.WithImages(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.AddAsync(invertedRequest, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);
		var notificationRequest = await MessageNotificationClient.PublishedAddedAsync(CancellationToken);

		// Assert
		notificationRequest.ShouldSatisfyInverted(invertedRequest, chatMessage);
	}

	[Fact]
	public async Task AddAsync_ShouldAddChatMessageImages_WhenRequestIsValid()
	{
		// Act
		var response = await ApiClient.AddAsync(_request, _accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		chatMessage.ChatMessageImages.ShouldSatisfy(_request);
	}

	[Fact]
	public async Task AddAsync_ShouldAddInvertedChatMessageImages_WhenRequestIsValid()
	{
		// Arrange
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.AddAsync(_invertedRequest, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		chatMessage.ChatMessageImages.ShouldSatisfyInverted(_invertedRequest);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldAddChatMessageImages_WhenRequestAndParticipantOneIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantOneId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		chatMessage.ChatMessageImages.ShouldSatisfy(request);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldAddInvertedChatMessageImages_WhenRequestAndParticipantOneIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _invertedRequestBuilder.WithParticipantOneId(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).WithId(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		chatMessage.ChatMessageImages.ShouldSatisfyInverted(request);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldAddChatMessageImages_WhenRequestAndParticipantTwoIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantTwoId(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, _accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		chatMessage.ChatMessageImages.ShouldSatisfy(request);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task AddAsync_ShouldAddInvertedChatMessageImages_WhenRequestAndParticipantTwoIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var invertedRequest = _invertedRequestBuilder.WithParticipantTwoId(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.AddAsync(invertedRequest, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		chatMessage.ChatMessageImages.ShouldSatisfyInverted(invertedRequest);
	}

	[Theory]
	[ChatMessageImagesEmptyData]
	[ChatMessageImagesJpegData]
	[ChatMessageImagesPngData]
	[ChatMessageImagesWebpData]
	[ChatMessageImagesJpegDifferentCaseData]
	[ChatMessageImagesPngDifferentCaseData]
	[ChatMessageImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldAddChatMessageImages_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithImages(transformer).Build();

		// Act
		var response = await ApiClient.AddAsync(request, _accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		chatMessage.ChatMessageImages.ShouldSatisfy(request);
	}

	[Theory]
	[ChatMessageImagesEmptyData]
	[ChatMessageImagesJpegData]
	[ChatMessageImagesPngData]
	[ChatMessageImagesWebpData]
	[ChatMessageImagesJpegDifferentCaseData]
	[ChatMessageImagesPngDifferentCaseData]
	[ChatMessageImagesWebpDifferentCaseData]
	public async Task AddAsync_ShouldAddInvertedChatMessageImages_WhenRequestAndImagesAreValid(
		IFormFileCollectionTransformer transformer)
	{
		// Arrange
		var invertedRequest = _invertedRequestBuilder.WithImages(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.AddAsync(invertedRequest, accessToken, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		chatMessage.ChatMessageImages.ShouldSatisfyInverted(invertedRequest);
	}
}
