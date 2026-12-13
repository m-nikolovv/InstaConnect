using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Tests.Features.PostCommentImages.Builders;
using InstaConnect.Posts.Tests.Features.PostCommentLikes.Builders;
using InstaConnect.Posts.Tests.Features.PostComments.Builders;
using InstaConnect.Posts.Tests.Features.PostLikes.Builders;

namespace InstaConnect.Posts.Tests.Features.PostCommentLikes.Utilities;

public abstract class BasePostCommentLikeTest : BaseTest
{
	protected UserBuilderFactory UserBuilderFactory { get; }
	protected UserBuilder UserBuilder { get; }
	protected User User { get; }
	protected ICollection<User> Users { get; }

	protected UserIdBuilderFactory UserIdBuilderFactory { get; }
	protected UserIdBuilder UserIdBuilder { get; }
	protected UserId UserId { get; }

	protected PostBuilderFactory PostBuilderFactory { get; }
	protected PostBuilder PostBuilder { get; }
	protected Post Post { get; }
	protected ICollection<Post> Posts { get; }

	protected PostLikeBuilderFactory PostLikeBuilderFactory { get; }
	protected PostLikeBuilder PostLikeBuilder { get; }
	protected PostLike PostLike { get; }
	protected ICollection<PostLike> PostLikes { get; }

	protected PostImageBuilderFactory PostImageBuilderFactory { get; }
	protected PostImageBuilder PostImageBuilder { get; }
	protected PostImage PostImage { get; }
	protected ICollection<PostImage> PostImages { get; }

	protected PostCommentBuilderFactory PostCommentBuilderFactory { get; }
	protected PostCommentBuilder PostCommentBuilder { get; }
	protected PostComment PostComment { get; }
	protected ICollection<PostComment> PostComments { get; }

	protected PostCommentIdBuilderFactory PostCommentIdBuilderFactory { get; }
	protected PostCommentIdBuilder PostCommentIdBuilder { get; }
	protected PostCommentId PostCommentId { get; }

	protected PostCommentImageBuilderFactory PostCommentImageBuilderFactory { get; }
	protected PostCommentImageBuilder PostCommentImageBuilder { get; }
	protected PostCommentImage PostCommentImage { get; }
	protected ICollection<PostCommentImage> PostCommentImages { get; }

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

	protected ICollection<PostCommentLike> PostCommentPostCommentLikes { get; }
	protected PostCommentLikeIdRangeBuilderFactory PostCommentPostCommentLikeIdRangeBuilderFactory { get; }
	protected PostCommentLikeIdRangeBuilder PostCommentPostCommentLikeIdRangeBuilder { get; }
	protected ICollection<PostCommentLikeId> PostCommentPostCommentLikeIds { get; }
	protected ICollection<PostCommentLikeResponse> PostCommentPostCommentLikeResponses { get; }

	protected BasePostCommentLikeTest()
	{
		UserBuilderFactory = new();
		UserBuilder = UserBuilderFactory.Create();
		User = UserBuilder.Build();
		Users = User.Generate();

		UserIdBuilderFactory = new();
		UserIdBuilder = UserIdBuilderFactory.Create(User.Id);
		UserId = UserIdBuilder.Build();

		PostBuilderFactory = new();
		PostBuilder = PostBuilderFactory.Create(User);
		Post = PostBuilder.BuildAttached();
		Posts = Post.GenerateAttached(Users);

		PostLikeBuilderFactory = new();
		PostLikeBuilder = PostLikeBuilderFactory.Create(Post, User);
		PostLike = PostLikeBuilder.BuildAttached();
		PostLikes = PostLike.GenerateAttached(Posts, Users);

		PostImageBuilderFactory = new();
		PostImageBuilder = PostImageBuilderFactory.Create(Post);
		PostImage = PostImageBuilder.BuildAttached();
		PostImages = PostImage.GenerateAttached(Posts);

		PostCommentBuilderFactory = new();
		PostCommentBuilder = PostCommentBuilderFactory.Create(Post, User);
		PostComment = PostCommentBuilder.BuildAttached();
		PostComments = PostComment.GenerateAttached(Posts, Users);

		PostCommentIdBuilderFactory = new();
		PostCommentIdBuilder = PostCommentIdBuilderFactory.Create(PostComment.Id);
		PostCommentId = PostCommentIdBuilder.Build();

		PostCommentImageBuilderFactory = new();
		PostCommentImageBuilder = PostCommentImageBuilderFactory.Create(PostComment);
		PostCommentImage = PostCommentImageBuilder.BuildAttached();
		PostCommentImages = PostCommentImage.GenerateAttached(PostComments);

		PostCommentLikeBuilderFactory = new();
		PostCommentLikeBuilder = PostCommentLikeBuilderFactory.Create(PostComment, User);
		PostCommentLike = PostCommentLikeBuilder.BuildAttached();
		PostCommentLikes = PostCommentLike.GenerateAttached(PostComments, Users);

		PostCommentLikeIdBuilderFactory = new();
		PostCommentLikeIdBuilder = PostCommentLikeIdBuilderFactory.Create(PostCommentLike.Id);
		PostCommentLikeId = PostCommentLikeIdBuilder.Build();

		PostCommentLikeIdRangeBuilderFactory = new();
		PostCommentLikeIdRangeBuilder = PostCommentLikeIdRangeBuilderFactory.Create([.. PostCommentLikes.Select(p => p.Id)]);
		PostCommentLikeIds = PostCommentLikeIdRangeBuilder.Build();

		PostCommentPostCommentLikes = [.. PostComment.PostCommentLikes];
		PostCommentPostCommentLikeIdRangeBuilderFactory = new();
		PostCommentPostCommentLikeIdRangeBuilder = PostCommentPostCommentLikeIdRangeBuilderFactory.Create([.. PostCommentPostCommentLikes.Select(p => p.Id)]);
		PostCommentPostCommentLikeIds = PostCommentPostCommentLikeIdRangeBuilder.Build();
		PostCommentPostCommentLikeResponses = PostCommentPostCommentLikes.ToFullResponse(UserId);
	}
}
