using InstaConnect.Chats.Domain.Features.Chats.Models.Entities;
using InstaConnect.Chats.Domain.Features.Chats.Models.Requests;
using InstaConnect.Chats.Presentation.Features.Chats.Models.Requests;
using InstaConnect.Chats.Presentation.Tests.Features.Chats.Builders;
using InstaConnect.Chats.Presentation.Tests.Functional.Features.Chats.Utilities;
using InstaConnect.Chats.Presentation.Tests.Functional.Features.Users.Builders;
using InstaConnect.Chats.Tests.Features.Chats.DataAttributes.Page;
using InstaConnect.Chats.Tests.Features.Chats.DataAttributes.PageSize;
using InstaConnect.Chats.Tests.Features.Chats.DataAttributes.SortOrder;
using InstaConnect.Chats.Tests.Features.Chats.DataAttributes.SortTerm;
using InstaConnect.Chats.Tests.Features.Users.DataAttributes.Name;
using InstaConnect.Common.Domain.Features.AccessTokens.Models;

namespace InstaConnect.Chats.Presentation.Tests.Functional.Features.Chats.Endpoints;

public class GetAllCurrentChatsFunctionalTests : BaseChatPresentationQueryFunctionalTest
{
	private readonly GetAllCurrentChatsApiRequestBuilderFactory _requestBuilderFactory;
	private readonly GetAllCurrentChatsApiRequestBuilder _requestBuilder;
	private readonly GetAllCurrentChatsApiRequest _request;

	private readonly GetAllCurrentChatsApiRequestBuilder _invertedRequestBuilder;
	private readonly GetAllCurrentChatsApiRequest _invertedRequest;

	private readonly AccessTokenBuilderFactory _accessTokenBuilderFactory;
	private readonly AccessTokenBuilder _accessTokenBuilder;
	private readonly AccessToken _accessToken;

	public GetAllCurrentChatsFunctionalTests(ChatsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(Chat, UserId);
		_request = _requestBuilder.Build();

		_invertedRequestBuilder = _requestBuilderFactory.Create(Chat, UserId).WithCurrentUserId(ParticipantTwoId).WithParticipantTwoName(ParticipantOne.Name);
		_invertedRequest = _invertedRequestBuilder.Build();

		_accessTokenBuilderFactory = new(BaseAccessTokenGenerator);
		_accessTokenBuilder = _accessTokenBuilderFactory.Create(User);
		_accessToken = _accessTokenBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupGetAllChatsAsync(
			ParticipantOnes,
			ParticipantTwos,
			Chats,
			ChatMessages,
			CancellationToken);
	}

	[Fact]
	public async Task GetAllCurrentAsync_ShouldReturnUnauthorizedStatusCode_WhenRequestIsUnauthorized()
	{
		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(_request, CancellationToken);

		// Assert
		response.ShouldBeUnauthorized();
	}

	[Theory]
	[UserNameTooLongData]
	public async Task GetAllCurrentAsync_ShouldHaveBadRequestStatusCode_WhenParticipantTwoNameIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantTwoName(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[UserNameTooLongWithMessageData]
	public async Task GetAllCurrentAsync_ShouldHaveBadRequestProblemDetails_WhenParticipantTwoNameIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantTwoName(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForParticipantTwoName(request, messageTransformer);
	}

	[Theory]
	[UserIdEmptyData]
	[UserIdTooShortData]
	[UserIdTooLongData]
	public async Task GetAllCurrentAsync_ShouldHaveBadRequestStatusCode_WhenCurrentUserIdIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCurrentUserId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[UserIdEmptyWithMessageData]
	[UserIdTooShortWithMessageData]
	[UserIdTooLongWithMessageData]
	public async Task GetAllCurrentAsync_ShouldHaveBadRequestProblemDetails_WhenCurrentUserIdIsInvalid(
		IStringTransformer transformer, IStringMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithCurrentUserId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentProblemDetailsAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForCurrentUserId(request, messageTransformer);
	}

	[Theory]
	[ChatsSortOrderEmptyData]
	public async Task GetAllCurrentAsync_ShouldHaveBadRequestStatusCode_WhenSortOrderIsInvalid(
		IEnumTransformer<CommonSortOrder> transformer)
	{
		// Arrange
		var request = _requestBuilder.WithSortOrder(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[ChatsSortOrderEmptyWithMessageData]
	public async Task GetAllCurrentAsync_ShouldHaveBadRequestProblemDetails_WhenSortOrderIsInvalid(
		IEnumTransformer<CommonSortOrder> transformer, IEnumMessageTransformer<CommonSortOrder> messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithSortOrder(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForSortOrder(request, messageTransformer);
	}

	[Theory]
	[ChatsSortTermEmptyData]
	public async Task GetAllCurrentAsync_ShouldHaveBadRequestStatusCode_WhenSortTermIsInvalid(
		IEnumTransformer<ChatsSortTerm> transformer)
	{
		// Arrange
		var request = _requestBuilder.WithSortTerm(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[ChatsSortTermEmptyWithMessageData]
	public async Task GetAllCurrentAsync_ShouldHaveBadRequestProblemDetails_WhenSortTermIsInvalid(
		IEnumTransformer<ChatsSortTerm> transformer, IEnumMessageTransformer<ChatsSortTerm> messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithSortTerm(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForSortTerm(request, messageTransformer);
	}

	[Theory]
	[ChatPageTooSmallData]
	[ChatPageTooLargeData]
	public async Task GetAllCurrentAsync_ShouldHaveBadRequestStatusCode_WhenPageIsInvalid(
		IIntTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithPage(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[ChatPageTooSmallWithMessageData]
	[ChatPageTooLargeWithMessageData]
	public async Task GetAllCurrentAsync_ShouldHaveBadRequestProblemDetails_WhenPageIsInvalid(
		IIntTransformer transformer, IIntMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithPage(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForPage(request, messageTransformer);
	}

	[Theory]
	[ChatPageSizeTooSmallData]
	[ChatPageSizeTooLargeData]
	public async Task GetAllCurrentAsync_ShouldHaveBadRequestStatusCode_WhenPageSizeIsInvalid(
		IIntTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithPageSize(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeBadRequest();
	}

	[Theory]
	[ChatPageSizeTooSmallWithMessageData]
	[ChatPageSizeTooLargeWithMessageData]
	public async Task GetAllCurrentAsync_ShouldHaveBadRequestProblemDetails_WhenPageSizeIsInvalid(
		IIntTransformer transformer, IIntMessageTransformer messageTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithPageSize(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentProblemDetailsAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInvalidValidationForPageSize(request, messageTransformer);
	}

	[Fact]
	public async Task GetAllCurrentAsync_ShouldHaveNotFoundStatusCode_WhenParticipantOneNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(ParticipantOne, CancellationToken);

		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeNotFound();
	}

	[Fact]
	public async Task GetAllCurrentAsync_ShouldHaveParticipantOneNotFoundProblemDetails_WhenParticipantOneNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(ParticipantOne, CancellationToken);

		// Act
		var response = await ApiClient.GetAllCurrentProblemDetailsAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyParticipantOneNotFound(_request);
	}

	[Fact]
	public async Task GetAllCurrentAsync_ShouldHaveOkStatusCode_WhenRequestIsValid()
	{
		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Fact]
	public async Task GetAllCurrentAsync_ShouldHaveInvertedOkStatusCode_WhenRequestIsValid()
	{
		// Arrange
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(_invertedRequest, accessToken, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Theory]
	[UserNameNullData]
	[UserNameEmptyData]
	[UserNameDifferentCaseData]
	public async Task GetAllCurrentAsync_ShouldHaveOkStatusCode_WhenRequestAndParticipantTwoNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantTwoName(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Theory]
	[UserNameNullData]
	[UserNameEmptyData]
	[UserNameDifferentCaseData]
	public async Task GetAllCurrentAsync_ShouldHaveInvertedOkStatusCode_WhenRequestAndParticipantTwoNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var invertedRequest = _invertedRequestBuilder.WithParticipantTwoName(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(invertedRequest, accessToken, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetAllCurrentAsync_ShouldHaveOkStatusCode_WhenRequestAndCurrentUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCurrentUserId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetAllCurrentAsync_ShouldHaveInvertedOkStatusCode_WhenRequestAndCurrentUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _invertedRequestBuilder.WithCurrentUserId(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).WithId(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Theory]
	[ChatsSortOrderAscendingData]
	[ChatsSortOrderDescendingData]
	public async Task GetAllCurrentAsync_ShouldHaveOkStatusCode_WhenRequestAndSortOrderAreValid(
		IEnumTransformer<CommonSortOrder> transformer)
	{
		// Arrange
		var request = _requestBuilder.WithSortOrder(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Theory]
	[ChatsSortOrderAscendingData]
	[ChatsSortOrderDescendingData]
	public async Task GetAllCurrentAsync_ShouldHaveInvertedOkStatusCode_WhenRequestAndSortOrderAreValid(
		IEnumTransformer<CommonSortOrder> transformer)
	{
		// Arrange
		var invertedRequest = _invertedRequestBuilder.WithSortOrder(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(invertedRequest, accessToken, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Theory]
	[ChatsSortTermCreatedAtData]
	[ChatsSortTermParticipantTwoNameData]
	public async Task GetAllCurrentAsync_ShouldHaveOkStatusCode_WhenRequestAndSortTermAreValid(
		IEnumTransformer<ChatsSortTerm> transformer)
	{
		// Arrange
		var request = _requestBuilder.WithSortTerm(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Theory]
	[ChatsSortTermCreatedAtData]
	[ChatsSortTermParticipantTwoNameData]
	public async Task GetAllCurrentAsync_ShouldHaveInvertedOkStatusCode_WhenRequestAndSortTermAreValid(
		IEnumTransformer<ChatsSortTerm> transformer)
	{
		// Arrange
		var invertedRequest = _invertedRequestBuilder.WithSortTerm(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.GetAllCurrentStatusCodeAsync(invertedRequest, accessToken, CancellationToken);

		// Assert
		response.ShouldBeOk();
	}

	[Fact]
	public async Task GetAllCurrentAsync_ShouldReturnResponse_WhenRequestIsValid()
	{
		// Act
		var response = await ApiClient.GetAllCurrentAsync(_request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfy(_request, ParticipantOne, Chats);
	}

	[Fact]
	public async Task GetAllCurrentAsync_ShouldReturnInvertedResponse_WhenRequestIsValid()
	{
		// Arrange
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.GetAllCurrentAsync(_invertedRequest, accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInverted(_invertedRequest, ParticipantTwo, Chats);
	}

	[Theory]
	[UserNameNullData]
	[UserNameEmptyData]
	[UserNameDifferentCaseData]
	public async Task GetAllCurrentAsync_ShouldReturnResponse_WhenRequestAndParticipantTwoNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithParticipantTwoName(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, ParticipantOne, Chats);
	}

	[Theory]
	[UserNameNullData]
	[UserNameEmptyData]
	[UserNameDifferentCaseData]
	public async Task GetAllCurrentAsync_ShouldReturnInvertedResponse_WhenRequestAndParticipantTwoNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var invertedRequest = _invertedRequestBuilder.WithParticipantTwoName(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.GetAllCurrentAsync(invertedRequest, accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInverted(invertedRequest, ParticipantTwo, Chats);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetAllCurrentAsync_ShouldReturnResponse_WhenRequestAndCurrentUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _requestBuilder.WithCurrentUserId(transformer).Build();
		var accessToken = _accessTokenBuilder.WithId(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, ParticipantOne, Chats);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetAllCurrentAsync_ShouldReturnInvertedResponse_WhenRequestAndCurrentUserIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var request = _invertedRequestBuilder.WithCurrentUserId(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).WithId(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentAsync(request, accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInverted(request, ParticipantTwo, Chats);
	}

	[Theory]
	[ChatsSortOrderWithAscendingTermData]
	[ChatsSortOrderWithDescendingTermData]
	public async Task GetAllCurrentAsync_ShouldReturnResponse_WhenRequestAndSortOrderAreValid(
		IEnumTransformer<CommonSortOrder> transformer, ISortEnumTermTransformer<Chat> termTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithSortOrder(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, ParticipantOne, Chats, termTransformer);
	}

	[Theory]
	[ChatsSortOrderWithAscendingTermData]
	[ChatsSortOrderWithDescendingTermData]
	public async Task GetAllCurrentAsync_ShouldReturnInvertedResponse_WhenRequestAndSortOrderAreValid(
		IEnumTransformer<CommonSortOrder> transformer, ISortEnumTermTransformer<Chat> termTransformer)
	{
		// Arrange
		var invertedRequest = _invertedRequestBuilder.WithSortOrder(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.GetAllCurrentAsync(invertedRequest, accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInverted(invertedRequest, ParticipantTwo, Chats, termTransformer);
	}

	[Theory]
	[ChatsSortTermWithCreatedAtTermData]
	[ChatsSortTermWithParticipantTwoNameTermData]
	public async Task GetAllCurrentAsync_ShouldReturnResponse_WhenRequestAndSortTermAreValid(
		IEnumTransformer<ChatsSortTerm> transformer, ISortEnumTermTransformer<Chat> termTransformer)
	{
		// Arrange
		var request = _requestBuilder.WithSortTerm(transformer).Build();

		// Act
		var response = await ApiClient.GetAllCurrentAsync(request, _accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfy(request, ParticipantOne, Chats, termTransformer);
	}

	[Theory]
	[ChatsSortTermWithCreatedAtTermData]
	[ChatsSortTermWithParticipantTwoNameTermData]
	public async Task GetAllCurrentAsync_ShouldReturnInvertedResponse_WhenRequestAndSortTermAreValid(
		IEnumTransformer<ChatsSortTerm> transformer, ISortEnumTermTransformer<Chat> termTransformer)
	{
		// Arrange
		var invertedRequest = _invertedRequestBuilder.WithSortTerm(transformer).Build();
		var accessToken = _accessTokenBuilderFactory.Create(ParticipantTwo).Build();

		// Act
		var response = await ApiClient.GetAllCurrentAsync(invertedRequest, accessToken, CancellationToken);

		// Assert
		response.ShouldSatisfyInverted(invertedRequest, ParticipantTwo, Chats, termTransformer);
	}
}
