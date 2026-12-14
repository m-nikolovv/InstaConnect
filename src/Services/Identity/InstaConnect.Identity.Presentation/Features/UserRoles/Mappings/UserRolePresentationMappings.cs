using InstaConnect.Identity.Application.Features.UserRoles.Commands.Add;
using InstaConnect.Identity.Application.Features.UserRoles.Commands.Delete;
using InstaConnect.Identity.Application.Features.UserRoles.Models;
using InstaConnect.Identity.Application.Features.UserRoles.Queries.GetAll;
using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Responses;

namespace InstaConnect.Identity.Presentation.Features.UserRoles.Mappings;

internal class UserRolePresentationMappings : IRegister
{
	public void Register(TypeAdapterConfig config)
	{
		config.NewConfig<GetAllUserRolesApiRequest, GetAllUserRolesQueryRequest>()
			.ConstructUsing(src => new(
				src.Id,
				src.CurrentId,
				src.SortOrder,
				src.SortTerm,
				src.Page,
				src.PageSize));

		config.NewConfig<GetAllUserRolesQueryResponse, GetAllUserRolesApiResponse>()
			.ConstructUsing(src => new(src.Response.Adapt<UserRoleCollectionApiResponse>(config)));

		config.NewConfig<AddUserRoleApiRequest, AddUserRoleCommandRequest>()
			.ConstructUsing(src => new(
				src.Id,
				src.Body.Role));

		config.NewConfig<AddUserRoleCommandResponse, AddUserRoleApiResponse>()
			.ConstructUsing(src => new(src.Response.Adapt<UserRoleIdApiResponse>(config)));

		config.NewConfig<DeleteUserRoleApiRequest, DeleteUserRoleCommandRequest>()
			.ConstructUsing(src => new(src.Id, src.Role));

		config.NewConfig<UserRoleIdCommandResponse, UserRoleIdApiResponse>()
			.ConstructUsing(src => new(src.Id, src.Role));

		config.NewConfig<UserRoleQueryResponse, UserRoleApiResponse>()
			.ConstructUsing(src => new(
				  src.Id,
				  src.Role,
				  src.User.Adapt<UserApiResponse>(config),
				  src.CreatedAtUtc));

		config.NewConfig<UserRoleCollectionQueryResponse, UserRoleCollectionApiResponse>()
			.ConstructUsing(src => new(
				  src.User.Adapt<UserApiResponse>(config),
				  src.UserRoles.Adapt<ICollection<UserRoleApiResponse>>(config),
				  src.Page,
				  src.PageSize,
				  src.TotalCount,
				  src.HasNextPage,
				  src.HasPreviousPage));
	}
}
