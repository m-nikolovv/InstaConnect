using InstaConnect.Common.Domain.Features.Mappers.Abstractions;
using InstaConnect.Common.Events.Features.Events.Abstractions;
using InstaConnect.Identity.Domain.Features.UserRoles.Exceptions;
using InstaConnect.Identity.Events.Features.UserRoles;

namespace InstaConnect.Identity.Domain.Features.UserRoles.Helpers;

internal class UserRoleCommandService : IUserRoleCommandService
{
	private readonly IApplicationMapper _mapper;
	private readonly IEventPublisher _eventPublisher;
	private readonly IUserRoleFactory _roleFactory;
	private readonly IUserCommandRepository _repository;
	private readonly IUserRoleCommandRepository _roleRepository;
	private readonly IUserRoleNotificationService _notificationService;
	private readonly IUserRoleIncludeBuilderFactory _roleIncludeBuilderFactory;

	public UserRoleCommandService(
		IApplicationMapper mapper,
		IEventPublisher eventPublisher,
		IUserRoleFactory roleFactory,
		IUserCommandRepository repository,
		IUserRoleCommandRepository roleRepository,
		IUserRoleNotificationService notificationService,
		IUserRoleIncludeBuilderFactory roleIncludeBuilderFactory)
	{
		_mapper = mapper;
		_eventPublisher = eventPublisher;
		_roleFactory = roleFactory;
		_repository = repository;
		_roleRepository = roleRepository;
		_notificationService = notificationService;
		_roleIncludeBuilderFactory = roleIncludeBuilderFactory;
	}

	public async Task<UserRoleId> AddAsync(AddUserRoleCommand command, CancellationToken cancellationToken)
	{
		var user = await _repository.GetByIdAsync(command.Id, cancellationToken);

		if (user == null)
		{
			throw new UserNotFoundException(command.Id);
		}

		var newUserRole = _roleFactory.Create(user.Id, command.Role).AddUser(user);
		var userRole = await _roleRepository.GetByIdAsync(newUserRole.Id, cancellationToken);

		if (userRole != null)
		{
			throw new UserRoleAlreadyExistsException(newUserRole.Id);
		}

		await _roleRepository.AddAsync(newUserRole, cancellationToken);

		await _eventPublisher.PublishAsync(
			_mapper.Map<UserRoleAddedEventRequest>(newUserRole), cancellationToken);

		await _notificationService.AddedAsync(
			_mapper.Map<UserRoleAddedNotificationRequest>(newUserRole), cancellationToken);

		return newUserRole.Id;
	}

	public async Task DeleteAsync(DeleteUserRoleCommand command, CancellationToken cancellationToken)
	{
		var userNotExists = !await _repository.ExistsByIdAsync(command.Id.Id, cancellationToken);

		if (userNotExists)
		{
			throw new UserNotFoundException(command.Id.Id);
		}

		var roleInclude = _roleIncludeBuilderFactory.Create().WithUser().Build();
		var userRole = await _roleRepository.GetByIdAsync(command.Id, roleInclude, cancellationToken);

		if (userRole == null)
		{
			throw new UserRoleNotFoundException(command.Id);
		}

		await _roleRepository.DeleteAsync(userRole, cancellationToken);

		await _eventPublisher.PublishAsync(
			_mapper.Map<UserRoleDeletedEventRequest>(userRole), cancellationToken);

		await _notificationService.DeletedAsync(
			_mapper.Map<UserRoleDeletedNotificationRequest>(userRole), cancellationToken);
	}
}
