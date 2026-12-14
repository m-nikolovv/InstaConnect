using InstaConnect.Identity.Application.Features.UserRoles.Commands.Add;
using InstaConnect.Identity.Application.Features.UserRoles.Commands.Delete;
using InstaConnect.Identity.Application.Features.UserRoles.Models;
using InstaConnect.Identity.Application.Features.UserRoles.Queries.GetAll;
using InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;
using InstaConnect.Identity.Domain.Features.UserRoles.Models.ValueObjects;

namespace InstaConnect.Identity.Application.Features.UserRoles.Mappings;

public class UserRoleApplicationMappings : IRegister
{
	public void Register(TypeAdapterConfig config)
	{
		config.NewConfig<GetAllUserRolesQueryRequest, GetAllUserRolesQuery>()
			.ConstructUsing(src => new(
									   new(
										   new(src.Id)),
									   new(
										   src.SortOrder,
										   src.SortTerm),
									   new(
										   src.Page,
										   src.PageSize),
									   new(
										   new(src.CurrentId))));

		config.NewConfig<UserRoleCollectionResponse, GetAllUserRolesQueryResponse>()
			.ConstructUsing(src => new(src.Adapt<UserRoleCollectionQueryResponse>(config)));

		config.NewConfig<UserRoleCollectionResponse, UserRoleCollectionQueryResponse>()
			.ConstructUsing(src => new(
				  src.User.Adapt<UserQueryResponse>(config),
				  src.UserRoles.Adapt<ICollection<UserRoleQueryResponse>>(config),
				  src.Page,
				  src.PageSize,
				  src.TotalCount,
				  src.HasNextPage,
				  src.HasPreviousPage));

		config.NewConfig<AddUserRoleCommandRequest, AddUserRoleCommand>()
			.ConstructUsing(src => new(
				new(src.Id),
				src.Role));

		config.NewConfig<UserRoleId, AddUserRoleCommandResponse>()
			.ConstructUsing(src => new(src.Adapt<UserRoleIdCommandResponse>(config)));

		config.NewConfig<DeleteUserRoleCommandRequest, DeleteUserRoleCommand>()
			.ConstructUsing(src => new(
									   new(
										   new(src.Id),
										   src.Role)));

		config.NewConfig<UserRoleId, UserRoleIdCommandResponse>()
			.ConstructUsing(src => new(src.Id.Id, src.Role));

		config.NewConfig<UserRoleResponse, UserRoleQueryResponse>()
			.ConstructUsing(src => new(
					src.Id.Id.Id,
					src.Id.Role,
					src.User.Adapt<UserQueryResponse>(),
					src.CreatedAtUtc));
	}
}
