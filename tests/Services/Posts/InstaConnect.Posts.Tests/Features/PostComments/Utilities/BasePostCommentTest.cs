using InstaConnect.Posts.Domain.Features.PostCommentImages.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostComments.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.Responses;
using InstaConnect.Posts.Tests.Features.PostCommentImages.Builders;
using InstaConnect.Posts.Tests.Features.PostCommentLikes.Builders;
using InstaConnect.Posts.Tests.Features.PostComments.Builders;
using InstaConnect.Posts.Tests.Features.PostLikes.Builders;

namespace InstaConnect.Posts.Tests.Features.PostComments.Utilities;

public abstract class BasePostCommentTest : BaseTest
{
	protected UserBuilderFactory UserBuilderFactory { get; }
	protected UserBuilder UserBuilder { get; }
	protected User User { get; }
	protected ICollection<User> Users { get; }

	protected UserIdBuilderFactory UserIdBuilderFactory { get; }
	protected UserIdBuilder UserIdBuilder { get; }
	protected UserId UserId { get; }

	protected UserIdRangeBuilderFactory UserIdRangeBuilderFactory { get; }
	protected UserIdRangeBuilder UserIdRangeBuilder { get; }
	protected ICollection<UserId> UserIds { get; }

	protected PostBuilderFactory PostBuilderFactory { get; }
	protected PostBuilder PostBuilder { get; }
	protected Post Post { get; }
	protected ICollection<Post> Posts { get; }

	protected PostIdBuilderFactory PostIdBuilderFactory { get; }
	protected PostIdBuilder PostIdBuilder { get; }
	protected PostId PostId { get; }

	protected PostIdRangeBuilderFactory PostIdRangeBuilderFactory { get; }
	protected PostIdRangeBuilder PostIdRangeBuilder { get; }
	protected ICollection<PostId> PostIds { get; }

	protected PostLikeBuilderFactory PostLikeBuilderFactory { get; }
	protected PostLikeBuilder PostLikeBuilder { get; }
	protected PostLike PostLike { get; }
	protected ICollection<PostLike> PostLikes { get; }

	protected PostLikeIdBuilderFactory PostLikeIdBuilderFactory { get; }
	protected PostLikeIdBuilder PostLikeIdBuilder { get; }
	protected PostLikeId PostLikeId { get; }

	protected PostLikeIdRangeBuilderFactory PostLikeIdRangeBuilderFactory { get; }
	protected PostLikeIdRangeBuilder PostLikeIdRangeBuilder { get; }
	protected ICollection<PostLikeId> PostLikeIds { get; }

	protected PostImageBuilderFactory PostImageBuilderFactory { get; }
	protected PostImageBuilder PostImageBuilder { get; }
	protected PostImage PostImage { get; }
	protected ICollection<PostImage> PostImages { get; }

	protected PostImageIdBuilderFactory PostImageIdBuilderFactory { get; }
	protected PostImageIdBuilder PostImageIdBuilder { get; }
	protected PostImageId PostImageId { get; }

	protected PostImageIdRangeBuilderFactory PostImageIdRangeBuilderFactory { get; }
	protected PostImageIdRangeBuilder PostImageIdRangeBuilder { get; }
	protected ICollection<PostImageId> PostImageIds { get; }

	protected PostCommentBuilderFactory PostCommentBuilderFactory { get; }
	protected PostCommentBuilder PostCommentBuilder { get; }
	protected PostComment PostComment { get; }
	protected ICollection<PostComment> PostComments { get; }

	protected PostCommentIdBuilderFactory PostCommentIdBuilderFactory { get; }
	protected PostCommentIdBuilder PostCommentIdBuilder { get; }
	protected PostCommentId PostCommentId { get; }

	protected PostCommentIdRangeBuilderFactory PostCommentIdRangeBuilderFactory { get; }
	protected PostCommentIdRangeBuilder PostCommentIdRangeBuilder { get; }
	protected ICollection<PostCommentId> PostCommentIds { get; }

	protected PostCommentImageBuilderFactory PostCommentImageBuilderFactory { get; }
	protected PostCommentImageBuilder PostCommentImageBuilder { get; }
	protected PostCommentImage PostCommentImage { get; }
	protected ICollection<PostCommentImage> PostCommentImages { get; }

	protected PostCommentImageIdBuilderFactory PostCommentImageIdBuilderFactory { get; }
	protected PostCommentImageIdBuilder PostCommentImageIdBuilder { get; }
	protected PostCommentImageId PostCommentImageId { get; }

	protected PostCommentImageIdRangeBuilderFactory PostCommentImageIdRangeBuilderFactory { get; }
	protected PostCommentImageIdRangeBuilder PostCommentImageIdRangeBuilder { get; }
	protected ICollection<PostCommentImageId> PostCommentImageIds { get; }

	protected PostCommentLikeBuilderFactory PostCommentLikeBuilderFactory { get; }
	protected PostCommentLikeBuilder PostCommentLikeBuilder { get; }
	protected PostCommentLike PostCommentLike { get; }
	protected ICollection<PostCommentLike> PostCommentLikes { get; }

	protected PostCommentLikeIdBuilderFactory PostCommentLikeIdBuilderFactory { get; }
	protected PostCommentLikeIdBuilder PostCommentLikeIdBuilder { get; }
	protected PostCommentLikeId PostCommentLikeId { get; }

	protected PostCommentLikeIdRangeBuilderFactory PostCommentLikeIdRangeBuilderFactory { get; }
	protected PostCommentLikeIdRangeBuilder PostCommentLikeIdRangeBuilder { get; }
	protected ICollection<PostCommentLikeId> PostCommentLikeIds { get; }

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
		UserBuilderFactory = new();
		UserBuilder = UserBuilderFactory.Create();
		User = UserBuilder.Build();
		Users = User.Generate();

		UserIdBuilderFactory = new();
		UserIdBuilder = UserIdBuilderFactory.Create(User.Id);
		UserId = UserIdBuilder.Build();

		UserIdRangeBuilderFactory = new();
		UserIdRangeBuilder = UserIdRangeBuilderFactory.Create(Users.Ids);
		UserIds = UserIdRangeBuilder.Build();

		PostBuilderFactory = new();
		PostBuilder = PostBuilderFactory.Create(User);
		Post = PostBuilder.BuildAttached();
		Posts = Post.GenerateAttached(Users);

		PostIdBuilderFactory = new();
		PostIdBuilder = PostIdBuilderFactory.Create(Post.Id);
		PostId = PostIdBuilder.Build();

		PostIdRangeBuilderFactory = new();
		PostIdRangeBuilder = PostIdRangeBuilderFactory.Create(Posts.Ids);
		PostIds = PostIdRangeBuilder.Build();

		PostLikeBuilderFactory = new();
		PostLikeBuilder = PostLikeBuilderFactory.Create(Post, User);
		PostLike = PostLikeBuilder.BuildAttached();
		PostLikes = PostLike.GenerateAttached(Posts, Users);

		PostLikeIdBuilderFactory = new();
		PostLikeIdBuilder = PostLikeIdBuilderFactory.Create(PostLike.Id);
		PostLikeId = PostLikeIdBuilder.Build();

		PostLikeIdRangeBuilderFactory = new();
		PostLikeIdRangeBuilder = PostLikeIdRangeBuilderFactory.Create(PostLikes.Ids);
		PostLikeIds = PostLikeIdRangeBuilder.Build();

		PostImageBuilderFactory = new();
		PostImageBuilder = PostImageBuilderFactory.Create(Post);
		PostImage = PostImageBuilder.BuildAttached();
		PostImages = PostImage.GenerateAttached(Posts);

		PostImageIdBuilderFactory = new();
		PostImageIdBuilder = PostImageIdBuilderFactory.Create(PostImage.Id);
		PostImageId = PostImageIdBuilder.Build();

		PostImageIdRangeBuilderFactory = new();
		PostImageIdRangeBuilder = PostImageIdRangeBuilderFactory.Create(PostImages.Ids);
		PostImageIds = PostImageIdRangeBuilder.Build();

		PostCommentBuilderFactory = new();
		PostCommentBuilder = PostCommentBuilderFactory.Create(Post, User);
		PostComment = PostCommentBuilder.BuildAttached();
		PostComments = PostComment.GenerateAttached(Posts, Users);

		PostCommentIdBuilderFactory = new();
		PostCommentIdBuilder = PostCommentIdBuilderFactory.Create(PostComment.Id);
		PostCommentId = PostCommentIdBuilder.Build();

		PostCommentIdRangeBuilderFactory = new();
		PostCommentIdRangeBuilder = PostCommentIdRangeBuilderFactory.Create(PostComments.Ids);
		PostCommentIds = PostCommentIdRangeBuilder.Build();

		PostCommentImageBuilderFactory = new();
		PostCommentImageBuilder = PostCommentImageBuilderFactory.Create(PostComment);
		PostCommentImage = PostCommentImageBuilder.BuildAttached();
		PostCommentImages = PostCommentImage.GenerateAttached(PostComments);

		PostCommentImageIdBuilderFactory = new();
		PostCommentImageIdBuilder = PostCommentImageIdBuilderFactory.Create(PostCommentImage.Id);
		PostCommentImageId = PostCommentImageIdBuilder.Build();

		PostCommentImageIdRangeBuilderFactory = new();
		PostCommentImageIdRangeBuilder = PostCommentImageIdRangeBuilderFactory.Create(PostCommentImages.Ids);
		PostCommentImageIds = PostCommentImageIdRangeBuilder.Build();

		PostCommentLikeBuilderFactory = new();
		PostCommentLikeBuilder = PostCommentLikeBuilderFactory.Create(PostComment, User);
		PostCommentLike = PostCommentLikeBuilder.BuildAttached();
		PostCommentLikes = PostCommentLike.GenerateAttached(PostComments, Users);

		PostCommentLikeIdBuilderFactory = new();
		PostCommentLikeIdBuilder = PostCommentLikeIdBuilderFactory.Create(PostCommentLike.Id);
		PostCommentLikeId = PostCommentLikeIdBuilder.Build();

		PostCommentLikeIdRangeBuilderFactory = new();
		PostCommentLikeIdRangeBuilder = PostCommentLikeIdRangeBuilderFactory.Create(PostCommentLikes.Ids);
		PostCommentLikeIds = PostCommentLikeIdRangeBuilder.Build();

		PostCommentPostCommentImages = [.. PostComment.PostCommentImages];
		PostCommentPostCommentImageIdRangeBuilderFactory = new();
		PostCommentPostCommentImageIdRangeBuilder = PostCommentPostCommentImageIdRangeBuilderFactory.Create(PostCommentPostCommentImages.Ids);
		PostCommentPostCommentImageIds = PostCommentPostCommentImageIdRangeBuilder.Build();
		PostCommentPostCommentImageResponses = PostCommentPostCommentImages.ToFullResponse();

		PostCommentPostCommentLikes = [.. PostComment.PostCommentLikes];
		PostCommentPostCommentLikeIdRangeBuilderFactory = new();
		PostCommentPostCommentLikeIdRangeBuilder = PostCommentPostCommentLikeIdRangeBuilderFactory.Create(PostCommentPostCommentLikes.Ids);
		PostCommentPostCommentLikeIds = PostCommentPostCommentLikeIdRangeBuilder.Build();
		PostCommentPostCommentLikeResponses = PostCommentPostCommentLikes.ToFullResponse(UserId);

		PostPostLikes = [.. Post.PostLikes];
		PostPostLikeIdRangeBuilderFactory = new();
		PostPostLikeIdRangeBuilder = PostPostLikeIdRangeBuilderFactory.Create(PostPostLikes.Ids);
		PostPostLikeIds = PostPostLikeIdRangeBuilder.Build();
		PostPostLikeResponses = PostPostLikes.ToFullResponse(UserId);

		PostPostComments = [.. Post.PostComments];
		PostPostCommentIdRangeBuilderFactory = new();
		PostPostCommentIdRangeBuilder = PostPostCommentIdRangeBuilderFactory.Create(PostPostComments.Ids);
		PostPostCommentIds = PostPostCommentIdRangeBuilder.Build();
		PostPostCommentResponses = PostPostComments.ToFullResponse(UserId);

		PostPostCommentsPostCommentLikes = Post.PostComments.PostCommentLikes;
		PostPostCommentsPostCommentLikeIdRangeBuilderFactory = new();
		PostPostCommentsPostCommentLikeIdRangeBuilder = PostPostCommentsPostCommentLikeIdRangeBuilderFactory.Create(PostPostCommentsPostCommentLikes.Ids);
		PostPostCommentsPostCommentLikeIds = PostPostCommentsPostCommentLikeIdRangeBuilder.Build();
		PostPostCommentsPostCommentLikeResponses = PostPostCommentsPostCommentLikes.ToFullResponse(UserId);
	}
}
