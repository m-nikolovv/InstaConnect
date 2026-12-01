using InstaConnect.Posts.Domain.Features.PostImages.Models.Requests;
using InstaConnect.Posts.Events.Features.PostImages;

namespace InstaConnect.Posts.Domain.Features.PostImages.Mappings;

internal class PostImageDomainMappings : IRegister
{
	public void Register(TypeAdapterConfig config)
	{
		config.NewConfig<PostImage, PostImageEventRequest>()
			.ConstructUsing(src => new(
				src.Id.Id.Id,
				src.Id.ImageId,
				src.Url.Value,
				src.CreatedAtUtc));

		config.NewConfig<PostImage, PostImageNotificationRequest>()
			.ConstructUsing(src => new(
				src.Id.Id.Id,
				src.Id.ImageId,
				src.Url.Value,
				src.CreatedAtUtc));
	}
}
