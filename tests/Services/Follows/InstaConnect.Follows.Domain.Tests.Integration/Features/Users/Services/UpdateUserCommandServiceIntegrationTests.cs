using InstaConnect.Follows.Domain.Features.Users.Models.Requests;
using InstaConnect.Follows.Domain.Tests.Features.Users.Assertions;
using InstaConnect.Follows.Domain.Tests.Features.Users.Builders;
using InstaConnect.Follows.Domain.Tests.Integration.Features.Users.Utilities;
using InstaConnect.Follows.Tests.Features.Users.DataAttributes.Email;
using InstaConnect.Follows.Tests.Features.Users.DataAttributes.Name;
using InstaConnect.Follows.Tests.Features.Users.DataAttributes.ProfileImage;

namespace InstaConnect.Follows.Domain.Tests.Integration.Features.Users.Services;

public class UpdateUserCommandServiceIntegrationTests : BaseUserDomainCommandIntegrationTest
{
	private readonly UpdateUserCommandBuilderFactory _commandBuilderFactory;
	private readonly UpdateUserCommandBuilder _commandBuilder;
	private readonly UpdateUserCommand _command;

	public UpdateUserCommandServiceIntegrationTests(FollowsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_commandBuilderFactory = new();
		_commandBuilder = _commandBuilderFactory.Create(Follower);
		_command = _commandBuilder.Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupUpdateUserAsync(Followers, CancellationToken);
		await ServiceScope.SetupUpdateUserCacheAsync(
			Follower,
			Follows,
			FollowerId,
			CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldThrowUserNotFoundException_WhenUserNotFound()
	{
		// Arrange
		await ServiceScope.DeleteAsync(Follower, CancellationToken);

		// Assert
		await UserService.ShouldThrowUserNotFoundExceptionAsync(_command, CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldThrowUserEmailAlreadyExistsException_WhenUserEmailAlreadyExists()
	{
		// Arrange
		var email = Followers.FirstNot(Follower).Email;
		var command = _commandBuilder.WithEmail(email).Build();

		// Assert
		await UserService.ShouldThrowUserEmailAlreadyExistsExceptionAsync(command, CancellationToken);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldThrowUserEmailAlreadyExistsException_WhenUserEmailAlreadyExistsAndEmailIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var email = Followers.FirstNot(Follower).Email;
		var command = _commandBuilder.WithEmail(email, transformer).Build();

		// Assert
		await UserService.ShouldThrowUserEmailAlreadyExistsExceptionAsync(command, CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldThrowUserNameAlreadyExistsException_WhenUserNameAlreadyExists()
	{
		// Arrange
		var name = Followers.FirstNot(Follower).Name;
		var command = _commandBuilder.WithName(name).Build();

		// Assert
		await UserService.ShouldThrowUserNameAlreadyExistsExceptionAsync(command, CancellationToken);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldThrowUserNameAlreadyExistsException_WhenUserNameAlreadyExistsAndNameIsInvalid(
		IStringTransformer transformer)
	{
		// Arrange
		var name = Followers.FirstNot(Follower).Name;
		var command = _commandBuilder.WithName(name, transformer).Build();

		// Assert
		await UserService.ShouldThrowUserNameAlreadyExistsExceptionAsync(command, CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await UserService.UpdateAsync(_command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(_command, user);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task UpdateAsync_ShouldReturnResponse_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, user);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldReturnResponse_WhenCommandAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, user);
	}

	[Fact]
	public async Task UpdateAsync_ShouldReturnResponse_WhenNameHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithName(Follower.Name).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, user);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldReturnResponse_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(Follower.Name, transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, user);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldReturnResponse_WhenCommandAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, user);
	}

	[Fact]
	public async Task UpdateAsync_ShouldReturnResponse_WhenEmailHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithEmail(Follower.Email).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, user);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldReturnResponse_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(Follower.Email, transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, user);
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task UpdateAsync_ShouldReturnResponse_WhenCommandAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithProfileImage(transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		response.ShouldSatisfy(command, user);
	}

	[Fact]
	public async Task UpdateAsync_ShouldUpdateUser_WhenCommandIsValid()
	{
		// Act
		var response = await UserService.UpdateAsync(_command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(_command);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task UpdateAsync_ShouldUpdateUser_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(command);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldUpdateUser_WhenCommandAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(command);
	}

	[Fact]
	public async Task UpdateAsync_ShouldUpdateUser_WhenNameHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithName(Follower.Name).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(command);
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldUpdateUser_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(Follower.Name, transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(command);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldUpdateUser_WhenCommandAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(command);
	}

	[Fact]
	public async Task UpdateAsync_ShouldUpdateUser_WhenEmailHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithEmail(Follower.Email).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(command);
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldUpdateUser_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(Follower.Email, transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(command);
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task UpdateAsync_ShouldUpdateUser_WhenCommandAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithProfileImage(transformer).Build();

		// Act
		var response = await UserService.UpdateAsync(command, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(response, CancellationToken);

		// Assert
		user.ShouldSatisfy(command);
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenCommandIsValid()
	{
		// Act
		await UserService.UpdateAsync(_command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenCommandAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenNameHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithName(Follower.Name).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(Follower.Name, transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenCommandAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenEmailHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithEmail(Follower.Email).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(Follower.Email, transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenCommandAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithProfileImage(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(FollowerId, FollowerId, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowers_WhenCommandIsValid()
	{
		// Act
		await UserService.UpdateAsync(_command, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowers_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowers_WhenCommandAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowers_WhenNameHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithName(Follower.Name).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowers_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(Follower.Name, transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowers_WhenCommandAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowers_WhenEmailHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithEmail(Follower.Email).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowers_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(Follower.Email, transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowers_WhenCommandAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithProfileImage(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserFollowFollowers = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowerIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowers.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowings_WhenCommandIsValid()
	{
		// Act
		await UserService.UpdateAsync(_command, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowings_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithId(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowings_WhenCommandAndNameAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowings_WhenNameHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithName(Follower.Name).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserNameDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowings_WhenNameIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithName(Follower.Name, transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowings_WhenCommandAndEmailAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowings_WhenEmailHasNotChanged()
	{
		// Arrange
		var command = _commandBuilder.WithEmail(Follower.Email).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserEmailDifferentCaseData]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowings_WhenEmailIsValidAndHasNotChanged(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithEmail(Follower.Email, transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}

	[Theory]
	[UserProfileImageNullData]
	[UserProfileImageEmptyData]
	public async Task UpdateAsync_ShouldDeleteCachedUserFollowFollowings_WhenCommandAndProfileImageAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var command = _commandBuilder.WithProfileImage(transformer).Build();

		// Act
		await UserService.UpdateAsync(command, CancellationToken);
		var cachedUserFollowFollowings = await ServiceScope.GetCacheByIdRangeAsync(FollowerFollowFollowingIds, FollowerId, CancellationToken);

		// Assert
		cachedUserFollowFollowings.ShouldBeEmpty();
	}
}
