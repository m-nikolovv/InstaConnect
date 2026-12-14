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

		UserPosts = [.. User.Posts];
		UserPostIdRangeBuilderFactory = new();
		UserPostIdRangeBuilder = UserPostIdRangeBuilderFactory.Create(UserPosts.Ids);
		UserPostIds = UserPostIdRangeBuilder.Build();
		UserPostResponses = UserPosts.ToFullResponse(UserId);

		UserPostLikes = [.. User.PostLikes];
		UserPostLikeIdRangeBuilderFactory = new();
		UserPostLikeIdRangeBuilder = UserPostLikeIdRangeBuilderFactory.Create(UserPostLikes.Ids);
		UserPostLikeIds = UserPostLikeIdRangeBuilder.Build();
		UserPostLikeResponses = UserPostLikes.ToFullResponse(UserId);

		UserPostComments = [.. User.PostComments];
		UserPostCommentIdRangeBuilderFactory = new();
		UserPostCommentIdRangeBuilder = UserPostCommentIdRangeBuilderFactory.Create(UserPostComments.Ids);
		UserPostCommentIds = UserPostCommentIdRangeBuilder.Build();
		UserPostCommentResponses = UserPostComments.ToFullResponse(UserId);

		UserPostCommentLikes = [.. User.PostCommentLikes];
		UserPostCommentLikeIdRangeBuilderFactory = new();
		UserPostCommentLikeIdRangeBuilder = UserPostCommentLikeIdRangeBuilderFactory.Create(UserPostCommentLikes.Ids);
		UserPostCommentLikeIds = UserPostCommentLikeIdRangeBuilder.Build();
		UserPostCommentLikeResponses = UserPostCommentLikes.ToFullResponse(UserId);

		UserPostsPostImages = User.Posts.PostImages;
		UserPostsPostImageIdRangeBuilderFactory = new();
		UserPostsPostImageIdRangeBuilder = UserPostsPostImageIdRangeBuilderFactory.Create(UserPostsPostImages.Ids);
		UserPostsPostImageIds = UserPostsPostImageIdRangeBuilder.Build();
		UserPostsPostImageResponses = UserPostsPostImages.ToFullResponse();

		UserPostsPostLikes = User.Posts.PostLikes;
		UserPostsPostLikeIdRangeBuilderFactory = new();
		UserPostsPostLikeIdRangeBuilder = UserPostsPostLikeIdRangeBuilderFactory.Create(UserPostsPostLikes.Ids);
		UserPostsPostLikeIds = UserPostsPostLikeIdRangeBuilder.Build();
		UserPostsPostLikeResponses = UserPostsPostLikes.ToFullResponse(UserId);

		UserPostsPostComments = User.Posts.PostComments;
		UserPostsPostCommentIdRangeBuilderFactory = new();
		UserPostsPostCommentIdRangeBuilder = UserPostsPostCommentIdRangeBuilderFactory.Create(UserPostsPostComments.Ids);
		UserPostsPostCommentIds = UserPostsPostCommentIdRangeBuilder.Build();
		UserPostsPostCommentResponses = UserPostsPostComments.ToFullResponse(UserId);

		UserPostsPostCommentsPostCommentImages = User.Posts.PostComments.PostCommentImages;
		UserPostsPostCommentsPostCommentImageIdRangeBuilderFactory = new();
		UserPostsPostCommentsPostCommentImageIdRangeBuilder = UserPostsPostCommentsPostCommentImageIdRangeBuilderFactory.Create(UserPostsPostCommentsPostCommentImages.Ids);
		UserPostsPostCommentsPostCommentImageIds = UserPostsPostCommentsPostCommentImageIdRangeBuilder.Build();
		UserPostsPostCommentsPostCommentImageResponses = UserPostsPostCommentsPostCommentImages.ToFullResponse();

		UserPostsPostCommentsPostCommentLikes = User.Posts.PostComments.PostCommentLikes;
		UserPostsPostCommentsPostCommentLikeIdRangeBuilderFactory = new();
		UserPostsPostCommentsPostCommentLikeIdRangeBuilder = UserPostsPostCommentsPostCommentLikeIdRangeBuilderFactory.Create(UserPostsPostCommentsPostCommentLikes.Ids);
		UserPostsPostCommentsPostCommentLikeIds = UserPostsPostCommentsPostCommentLikeIdRangeBuilder.Build();
		UserPostsPostCommentsPostCommentLikeResponses = UserPostsPostCommentsPostCommentLikes.ToFullResponse(UserId);

		UserPostCommentsPostCommentImages = User.PostComments.PostCommentImages;
		UserPostCommentsPostCommentImageIdRangeBuilderFactory = new();
		UserPostCommentsPostCommentImageIdRangeBuilder = UserPostCommentsPostCommentImageIdRangeBuilderFactory.Create(UserPostCommentsPostCommentImages.Ids);
		UserPostCommentsPostCommentImageIds = UserPostCommentsPostCommentImageIdRangeBuilder.Build();
		UserPostCommentsPostCommentImageResponses = UserPostCommentsPostCommentImages.ToFullResponse();

		UserPostCommentsPostCommentLikes = User.PostComments.PostCommentLikes;
		UserPostCommentsPostCommentLikeIdRangeBuilderFactory = new();
		UserPostCommentsPostCommentLikeIdRangeBuilder = UserPostCommentsPostCommentLikeIdRangeBuilderFactory.Create(UserPostCommentsPostCommentLikes.Ids);
		UserPostCommentsPostCommentLikeIds = UserPostCommentsPostCommentLikeIdRangeBuilder.Build();
		UserPostCommentsPostCommentLikeResponses = UserPostCommentsPostCommentLikes.ToFullResponse(UserId);
	}
}
