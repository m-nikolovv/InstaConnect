using InstaConnect.Posts.Domain.Features.PostCommentImages.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostComments.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostImages.Models.Responses;
using InstaConnect.Posts.Domain.Features.PostLikes.Models.Responses;
using InstaConnect.Posts.Domain.Features.Posts.Models.Responses;
using InstaConnect.Posts.Tests.Features.PostCommentImages.Builders;
using InstaConnect.Posts.Tests.Features.PostCommentLikes.Builders;
using InstaConnect.Posts.Tests.Features.PostComments.Builders;
using InstaConnect.Posts.Tests.Features.PostLikes.Builders;

namespace InstaConnect.Posts.Tests.Features.Users.Utilities;

public abstract class BaseUserTest : BaseTest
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

	protected PostCommentImageBuilderFactory PostCommentImageBuilderFactory { get; }
	protected PostCommentImageBuilder PostCommentImageBuilder { get; }
	protected PostCommentImage PostCommentImage { get; }
	protected ICollection<PostCommentImage> PostCommentImages { get; }

	protected PostCommentLikeBuilderFactory PostCommentLikeBuilderFactory { get; }
	protected PostCommentLikeBuilder PostCommentLikeBuilder { get; }
	protected PostCommentLike PostCommentLike { get; }
	protected ICollection<PostCommentLike> PostCommentLikes { get; }

	protected ICollection<Post> UserPosts { get; }
	protected PostIdRangeBuilderFactory UserPostIdRangeBuilderFactory { get; }
	protected PostIdRangeBuilder UserPostIdRangeBuilder { get; }
	protected ICollection<PostId> UserPostIds { get; }
	protected ICollection<PostResponse> UserPostResponses { get; }

	protected ICollection<PostLike> UserPostLikes { get; }
	protected PostLikeIdRangeBuilderFactory UserPostLikeIdRangeBuilderFactory { get; }
	protected PostLikeIdRangeBuilder UserPostLikeIdRangeBuilder { get; }
	protected ICollection<PostLikeId> UserPostLikeIds { get; }
	protected ICollection<PostLikeResponse> UserPostLikeResponses { get; }

	protected ICollection<PostComment> UserPostComments { get; }
	protected PostCommentIdRangeBuilderFactory UserPostCommentIdRangeBuilderFactory { get; }
	protected PostCommentIdRangeBuilder UserPostCommentIdRangeBuilder { get; }
	protected ICollection<PostCommentId> UserPostCommentIds { get; }
	protected ICollection<PostCommentResponse> UserPostCommentResponses { get; }

	protected ICollection<PostCommentLike> UserPostCommentLikes { get; }
	protected PostCommentLikeIdRangeBuilderFactory UserPostCommentLikeIdRangeBuilderFactory { get; }
	protected PostCommentLikeIdRangeBuilder UserPostCommentLikeIdRangeBuilder { get; }
	protected ICollection<PostCommentLikeId> UserPostCommentLikeIds { get; }
	protected ICollection<PostCommentLikeResponse> UserPostCommentLikeResponses { get; }

	protected ICollection<PostImage> UserPostsPostImages { get; }
	protected PostImageIdRangeBuilderFactory UserPostsPostImageIdRangeBuilderFactory { get; }
	protected PostImageIdRangeBuilder UserPostsPostImageIdRangeBuilder { get; }
	protected ICollection<PostImageId> UserPostsPostImageIds { get; }
	protected ICollection<PostImageResponse> UserPostsPostImageResponses { get; }

	protected ICollection<PostLike> UserPostsPostLikes { get; }
	protected PostLikeIdRangeBuilderFactory UserPostsPostLikeIdRangeBuilderFactory { get; }
	protected PostLikeIdRangeBuilder UserPostsPostLikeIdRangeBuilder { get; }
	protected ICollection<PostLikeId> UserPostsPostLikeIds { get; }
	protected ICollection<PostLikeResponse> UserPostsPostLikeResponses { get; }

	protected ICollection<PostComment> UserPostsPostComments { get; }
	protected PostCommentIdRangeBuilderFactory UserPostsPostCommentIdRangeBuilderFactory { get; }
	protected PostCommentIdRangeBuilder UserPostsPostCommentIdRangeBuilder { get; }
	protected ICollection<PostCommentId> UserPostsPostCommentIds { get; }
	protected ICollection<PostCommentResponse> UserPostsPostCommentResponses { get; }

	protected ICollection<PostCommentImage> UserPostsPostCommentsPostCommentImages { get; }
	protected PostCommentImageIdRangeBuilderFactory UserPostsPostCommentsPostCommentImageIdRangeBuilderFactory { get; }
	protected PostCommentImageIdRangeBuilder UserPostsPostCommentsPostCommentImageIdRangeBuilder { get; }
	protected ICollection<PostCommentImageId> UserPostsPostCommentsPostCommentImageIds { get; }
	protected ICollection<PostCommentImageResponse> UserPostsPostCommentsPostCommentImageResponses { get; }

	protected ICollection<PostCommentLike> UserPostsPostCommentsPostCommentLikes { get; }
	protected PostCommentLikeIdRangeBuilderFactory UserPostsPostCommentsPostCommentLikeIdRangeBuilderFactory { get; }
	protected PostCommentLikeIdRangeBuilder UserPostsPostCommentsPostCommentLikeIdRangeBuilder { get; }
	protected ICollection<PostCommentLikeId> UserPostsPostCommentsPostCommentLikeIds { get; }
	protected ICollection<PostCommentLikeResponse> UserPostsPostCommentsPostCommentLikeResponses { get; }

	protected ICollection<PostCommentImage> UserPostCommentsPostCommentImages { get; }
	protected PostCommentImageIdRangeBuilderFactory UserPostCommentsPostCommentImageIdRangeBuilderFactory { get; }
	protected PostCommentImageIdRangeBuilder UserPostCommentsPostCommentImageIdRangeBuilder { get; }
	protected ICollection<PostCommentImageId> UserPostCommentsPostCommentImageIds { get; }
	protected ICollection<PostCommentImageResponse> UserPostCommentsPostCommentImageResponses { get; }

	protected ICollection<PostCommentLike> UserPostCommentsPostCommentLikes { get; }
	protected PostCommentLikeIdRangeBuilderFactory UserPostCommentsPostCommentLikeIdRangeBuilderFactory { get; }
	protected PostCommentLikeIdRangeBuilder UserPostCommentsPostCommentLikeIdRangeBuilder { get; }
	protected ICollection<PostCommentLikeId> UserPostCommentsPostCommentLikeIds { get; }
	protected ICollection<PostCommentLikeResponse> UserPostCommentsPostCommentLikeResponses { get; }

	protected BaseUserTest()
	{
		UserBuilderFactory = new();
		UserBuilder = UserBuilderFactory.Create();
		User = UserBuilder.Build();
		Users = User.Generate();

		UserIdBuilderFactory = new();
		UserIdBuilder = UserIdBuilderFactory.Create(User.Id);
		UserId = UserIdBuilder.Build();

		UserIdRangeBuilderFactory = new();
		UserIdRangeBuilder = UserIdRangeBuilderFactory.Create([.. Users.Select(p => p.Id)]);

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

		PostCommentImageBuilderFactory = new();
		PostCommentImageBuilder = PostCommentImageBuilderFactory.Create(PostComment);
		PostCommentImage = PostCommentImageBuilder.BuildAttached();
		PostCommentImages = PostCommentImage.GenerateAttached(PostComments);

		PostCommentLikeBuilderFactory = new();
		PostCommentLikeBuilder = PostCommentLikeBuilderFactory.Create(PostComment, User);
		PostCommentLike = PostCommentLikeBuilder.BuildAttached();
		PostCommentLikes = PostCommentLike.GenerateAttached(PostComments, Users);

		UserPosts = [.. User.Posts];
		UserPostIdRangeBuilderFactory = new();
		UserPostIdRangeBuilder = UserPostIdRangeBuilderFactory.Create([.. UserPosts.Select(p => p.Id)]);
		UserPostIds = UserPostIdRangeBuilder.Build();
		UserPostResponses = UserPosts.ToFullResponse(UserId);

		UserPostLikes = [.. User.PostLikes];
		UserPostLikeIdRangeBuilderFactory = new();
		UserPostLikeIdRangeBuilder = UserPostLikeIdRangeBuilderFactory.Create([.. UserPostLikes.Select(p => p.Id)]);
		UserPostLikeIds = UserPostLikeIdRangeBuilder.Build();
		UserPostLikeResponses = UserPostLikes.ToFullResponse(UserId);

		UserPostComments = [.. User.PostComments];
		UserPostCommentIdRangeBuilderFactory = new();
		UserPostCommentIdRangeBuilder = UserPostCommentIdRangeBuilderFactory.Create([.. UserPostComments.Select(p => p.Id)]);
		UserPostCommentIds = UserPostCommentIdRangeBuilder.Build();
		UserPostCommentResponses = UserPostComments.ToFullResponse(UserId);

		UserPostCommentLikes = [.. User.PostCommentLikes];
		UserPostCommentLikeIdRangeBuilderFactory = new();
		UserPostCommentLikeIdRangeBuilder = UserPostCommentLikeIdRangeBuilderFactory.Create([.. UserPostCommentLikes.Select(p => p.Id)]);
		UserPostCommentLikeIds = UserPostCommentLikeIdRangeBuilder.Build();
		UserPostCommentLikeResponses = UserPostCommentLikes.ToFullResponse(UserId);

		UserPostsPostImages = [.. User.Posts.SelectMany(p => p.PostImages)];
		UserPostsPostImageIdRangeBuilderFactory = new();
		UserPostsPostImageIdRangeBuilder = UserPostsPostImageIdRangeBuilderFactory.Create([.. UserPostsPostImages.Select(p => p.Id)]);
		UserPostsPostImageIds = UserPostsPostImageIdRangeBuilder.Build();
		UserPostsPostImageResponses = UserPostsPostImages.ToFullResponse();

		UserPostsPostLikes = [.. User.Posts.SelectMany(p => p.PostLikes)];
		UserPostsPostLikeIdRangeBuilderFactory = new();
		UserPostsPostLikeIdRangeBuilder = UserPostsPostLikeIdRangeBuilderFactory.Create([.. UserPostsPostLikes.Select(p => p.Id)]);
		UserPostsPostLikeIds = UserPostsPostLikeIdRangeBuilder.Build();
		UserPostsPostLikeResponses = UserPostsPostLikes.ToFullResponse(UserId);

		UserPostsPostComments = [.. User.Posts.SelectMany(p => p.PostComments)];
		UserPostsPostCommentIdRangeBuilderFactory = new();
		UserPostsPostCommentIdRangeBuilder = UserPostsPostCommentIdRangeBuilderFactory.Create([.. UserPostsPostComments.Select(p => p.Id)]);
		UserPostsPostCommentIds = UserPostsPostCommentIdRangeBuilder.Build();
		UserPostsPostCommentResponses = UserPostsPostComments.ToFullResponse(UserId);

		UserPostsPostCommentsPostCommentImages = [.. User.Posts.SelectMany(p => p.PostComments).SelectMany(p => p.PostCommentImages)];
		UserPostsPostCommentsPostCommentImageIdRangeBuilderFactory = new();
		UserPostsPostCommentsPostCommentImageIdRangeBuilder = UserPostsPostCommentsPostCommentImageIdRangeBuilderFactory.Create([.. UserPostsPostCommentsPostCommentImages.Select(p => p.Id)]);
		UserPostsPostCommentsPostCommentImageIds = UserPostsPostCommentsPostCommentImageIdRangeBuilder.Build();
		UserPostsPostCommentsPostCommentImageResponses = UserPostsPostCommentsPostCommentImages.ToFullResponse();

		UserPostsPostCommentsPostCommentLikes = [.. User.Posts.SelectMany(p => p.PostComments).SelectMany(p => p.PostCommentLikes)];
		UserPostsPostCommentsPostCommentLikeIdRangeBuilderFactory = new();
		UserPostsPostCommentsPostCommentLikeIdRangeBuilder = UserPostsPostCommentsPostCommentLikeIdRangeBuilderFactory.Create([.. UserPostsPostCommentsPostCommentLikes.Select(p => p.Id)]);
		UserPostsPostCommentsPostCommentLikeIds = UserPostsPostCommentsPostCommentLikeIdRangeBuilder.Build();
		UserPostsPostCommentsPostCommentLikeResponses = UserPostsPostCommentsPostCommentLikes.ToFullResponse(UserId);

		UserPostCommentsPostCommentImages = [.. User.PostComments.SelectMany(p => p.PostCommentImages)];
		UserPostCommentsPostCommentImageIdRangeBuilderFactory = new();
		UserPostCommentsPostCommentImageIdRangeBuilder = UserPostCommentsPostCommentImageIdRangeBuilderFactory.Create([.. UserPostCommentsPostCommentImages.Select(p => p.Id)]);
		UserPostCommentsPostCommentImageIds = UserPostCommentsPostCommentImageIdRangeBuilder.Build();
		UserPostCommentsPostCommentImageResponses = UserPostCommentsPostCommentImages.ToFullResponse();

		UserPostCommentsPostCommentLikes = [.. User.PostComments.SelectMany(p => p.PostCommentLikes)];
		UserPostCommentsPostCommentLikeIdRangeBuilderFactory = new();
		UserPostCommentsPostCommentLikeIdRangeBuilder = UserPostCommentsPostCommentLikeIdRangeBuilderFactory.Create([.. UserPostCommentsPostCommentLikes.Select(p => p.Id)]);
		UserPostCommentsPostCommentLikeIds = UserPostCommentsPostCommentLikeIdRangeBuilder.Build();
		UserPostCommentsPostCommentLikeResponses = UserPostCommentsPostCommentLikes.ToFullResponse(UserId);
	}
}
