using InstaConnect.Posts.Domain.Features.PostCommentImages.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostComments.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.Responses;
using InstaConnect.Posts.Tests.Features.PostCommentImages.Builders;
using InstaConnect.Posts.Tests.Features.PostCommentLikes.Builders;
using InstaConnect.Posts.Tests.Features.PostComments.Builders;
using InstaConnect.Posts.Tests.Features.PostLikes.Builders;

namespace InstaConnect.Posts.Tests.Features.PostComments.Utilities;

public abstract class BasePostCommentTest : BasePostsTest
{
	protected ICollection<PostCommentImage> PostCommentPostCommentImages { get; }
	protected PostCommentImageIdRangeBuilderFactory PostCommentPostCommentImageIdRangeBuilderFactory { get; }
	protected PostCommentImageIdRangeBuilder PostCommentPostCommentImageIdRangeBuilder { get; }
	protected ICollection<PostCommentImageId> PostCommentPostCommentImageIds { get; }
	protected ICollection<PostCommentImageResponse> PostCommentPostCommentImageResponses { get; }

	protected ICollection<PostCommentLike> PostCommentPostCommentLikes { get; }
	protected PostCommentLikeIdRangeBuilderFactory PostCommentPostCommentLikeIdRangeBuilderFactory { get; }
	protected PostCommentLikeIdRangeBuilder PostCommentPostCommentLikeIdRangeBuilder { get; }
	protected ICollection<PostCommentLikeId> PostCommentPostCommentLikeIds { get; }
	protected ICollection<PostCommentLikeResponse> PostCommentPostCommentLikeResponses { get; }

	protected ICollection<PostLike> PostPostLikes { get; }
	protected PostLikeIdRangeBuilderFactory PostPostLikeIdRangeBuilderFactory { get; }
	protected PostLikeIdRangeBuilder PostPostLikeIdRangeBuilder { get; }
	protected ICollection<PostLikeId> PostPostLikeIds { get; }
	protected ICollection<PostLikeResponse> PostPostLikeResponses { get; }

	protected ICollection<PostComment> PostPostComments { get; }
	protected PostCommentIdRangeBuilderFactory PostPostCommentIdRangeBuilderFactory { get; }
	protected PostCommentIdRangeBuilder PostPostCommentIdRangeBuilder { get; }
	protected ICollection<PostCommentId> PostPostCommentIds { get; }
	protected ICollection<PostCommentResponse> PostPostCommentResponses { get; }

	protected ICollection<PostCommentLike> PostPostCommentsPostCommentLikes { get; }
	protected PostCommentLikeIdRangeBuilderFactory PostPostCommentsPostCommentLikeIdRangeBuilderFactory { get; }
	protected PostCommentLikeIdRangeBuilder PostPostCommentsPostCommentLikeIdRangeBuilder { get; }
	protected ICollection<PostCommentLikeId> PostPostCommentsPostCommentLikeIds { get; }
	protected ICollection<PostCommentLikeResponse> PostPostCommentsPostCommentLikeResponses { get; }

	protected BasePostCommentTest()
	{
		PostCommentPostCommentImages = [.. PostComment.PostCommentImages];
		PostCommentPostCommentImageIdRangeBuilderFactory = new();
		PostCommentPostCommentImageIdRangeBuilder = PostCommentPostCommentImageIdRangeBuilderFactory.Create([.. PostCommentPostCommentImages.Select(p => p.Id)]);
		PostCommentPostCommentImageIds = PostCommentPostCommentImageIdRangeBuilder.Build();
		PostCommentPostCommentImageResponses = PostCommentPostCommentImages.ToFullResponse();

		PostCommentPostCommentLikes = [.. PostComment.PostCommentLikes];
		PostCommentPostCommentLikeIdRangeBuilderFactory = new();
		PostCommentPostCommentLikeIdRangeBuilder = PostCommentPostCommentLikeIdRangeBuilderFactory.Create([.. PostCommentPostCommentLikes.Select(p => p.Id)]);
		PostCommentPostCommentLikeIds = PostCommentPostCommentLikeIdRangeBuilder.Build();
		PostCommentPostCommentLikeResponses = PostCommentPostCommentLikes.ToFullResponse(UserId);

		PostPostLikes = [.. Post.PostLikes];
		PostPostLikeIdRangeBuilderFactory = new();
		PostPostLikeIdRangeBuilder = PostPostLikeIdRangeBuilderFactory.Create([.. PostPostLikes.Select(p => p.Id)]);
		PostPostLikeIds = PostPostLikeIdRangeBuilder.Build();
		PostPostLikeResponses = PostPostLikes.ToFullResponse(UserId);

		PostPostComments = [.. Post.PostComments];
		PostPostCommentIdRangeBuilderFactory = new();
		PostPostCommentIdRangeBuilder = PostPostCommentIdRangeBuilderFactory.Create([.. PostPostComments.Select(p => p.Id)]);
		PostPostCommentIds = PostPostCommentIdRangeBuilder.Build();
		PostPostCommentResponses = PostPostComments.ToFullResponse(UserId);

		PostPostCommentsPostCommentLikes = [.. Post.PostComments.SelectMany(p => p.PostCommentLikes)];
		PostPostCommentsPostCommentLikeIdRangeBuilderFactory = new();
		PostPostCommentsPostCommentLikeIdRangeBuilder = PostPostCommentsPostCommentLikeIdRangeBuilderFactory.Create([.. PostPostCommentsPostCommentLikes.Select(p => p.Id)]);
		PostPostCommentsPostCommentLikeIds = PostPostCommentsPostCommentLikeIdRangeBuilder.Build();
		PostPostCommentsPostCommentLikeResponses = PostPostCommentsPostCommentLikes.ToFullResponse(UserId);
	}
}
