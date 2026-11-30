using InstaConnect.Posts.Domain.Features.PostImages.Models.Requests;
using InstaConnect.Common.Domain.Features.Requests.Abstractions;
using InstaConnect.Identity.Events.Features.Users;
using InstaConnect.Posts.Domain.Tests.Features.Posts.Extensions;
using InstaConnect.Posts.Events.Features.PostImages;
using InstaConnect.Posts.Tests.Features.PostImages.Utilities;
using InstaConnect.Posts.Tests.Features.Posts.Extensions;

namespace InstaConnect.Posts.Domain.Tests.Features.Posts.Utilities;

public static class PostEquals
{
	extension(PostId response)
	{
		public bool Matches(
		AddPostCommand command,
		Post post)
		{
			return response.Matches(post.Id);
		}

		public bool Matches(
		UpdatePostCommand command,
		Post post)
		{
			return response.Matches(post.Id);
		}
	}

	extension(Post p)
	{
		public bool Matches(AddPostCommand command)
		{
			return p.Id.Id.IsNotNullOrEmptyOrWhiteSpace() &&
				   p.UserId.Matches(command.UserId) &&
				   p.Title == command.Title &&
				   p.Content == command.Content &&
				   p.Summary.Matches(p.GetSummary(command)) &&
				   p.CreatedAtUtc != default &&
				   p.UpdatedAtUtc != default;
		}

		public bool Matches(UpdatePostCommand command)
		{
			return p.Id.Matches(command.Id) &&
				   p.UserId.Matches(command.UserId) &&
				   p.Title == command.Title &&
				   p.Content == command.Content &&
				   p.Summary.Matches(p.GetSummary(command)) &&
				   p.CreatedAtUtc != default &&
				   p.UpdatedAtUtc != default;
		}

		public bool Matches(DeletePostCommand command)
		{
			return p.Id.Matches(command.Id) &&
				   p.UserId.Matches(command.UserId) &&
				   p.Title.IsNotNullOrEmptyOrWhiteSpace() &&
				   p.Content.IsNotNullOrEmptyOrWhiteSpace() &&
				   p.CreatedAtUtc != default &&
				   p.UpdatedAtUtc != default;
		}

		public bool MatchesFilter(PostsFilterQuery query)
		{
			return p.User.MatchesFilter(query) &&
				   p.Title.StartsWithOrdinalIgnoreCase(query.Title);
		}

		public bool MatchesFilter(PostsForUserFilterQuery query)
		{
			return p.UserId.Matches(query.UserId) &&
				   p.Title.StartsWithOrdinalIgnoreCase(query.Title);
		}
	}

	extension(User? u)
	{
		public bool MatchesFilter(PostsFilterQuery query)
		{
			return u != null &&
				   u.Name.Value.StartsWithOrdinalIgnoreCase(query.UserName.Value);
		}
	}

	extension(Url p)
	{
		public bool Matches(AddPostCommand command)
		{
			return command.Images.ContainsUrl(p);
		}
	}

	extension(ICollection<Url> p)
	{
		public bool Matches(AddPostCommand command)
		{
			return p.AllAndEmpty(command.Images, u => u.Matches(command));
		}
	}

	extension(PostImage p)
	{
		public bool Matches(AddPostCommand command)
		{
			return p.Id.Id.Id.IsNotNullOrEmptyOrWhiteSpace() &&
				   p.Id.ImageId.IsNotNullOrEmptyOrWhiteSpace() &&
				   p.Url.Matches(command) &&
				   p.CreatedAtUtc != default;
		}
	}

	extension(ICollection<PostImage> p)
	{
		public bool Matches(AddPostCommand command)
		{
			return p.AllAndEmpty(command.Images, pi => pi.Matches(command));
		}
	}

	extension(PostAddedEventRequest p)
	{
		public bool Matches(AddPostCommand command, Post post)
		{
			return p.Post.Matches(command, post);
		}
	}

	extension(PostUpdatedEventRequest p)
	{
		public bool Matches(UpdatePostCommand command, Post post)
		{
			return p.Post.Matches(command, post);
		}
	}

	extension(PostDeletedEventRequest p)
	{
		public bool Matches(DeletePostCommand command, Post post)
		{
			return p.Post.Matches(command, post);
		}
	}

	extension(PostEventRequest request)
	{
		public bool Matches(AddPostCommand command, Post? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(entity.Id.Id) &&
				   request.UserId.EqualsOrdinalIgnoreCase(command.UserId.Id) &&
				   request.User.Matches(command, entity.User) &&
				   request.PostImages.Matches(command, entity.PostImages.To(command)) &&
				   request.Title == command.Title &&
				   request.Content == command.Content &&
				   request.Summary == entity.GetSummary(command) &&
				   request.CreatedAtUtc == entity.CreatedAtUtc &&
				   request.UpdatedAtUtc == entity.UpdatedAtUtc;
		}

		public bool Matches(UpdatePostCommand command, Post? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.Id.Id) &&
				   request.UserId.EqualsOrdinalIgnoreCase(command.UserId.Id) &&
				   request.User.Matches(command, entity.User) &&
				   request.PostImages.Matches(command, entity.PostImages) &&
				   request.Title == command.Title &&
				   request.Content == command.Content &&
				   request.Summary == entity.GetSummary(command) &&
				   request.CreatedAtUtc == entity.CreatedAtUtc &&
				   request.UpdatedAtUtc == entity.UpdatedAtUtc;
		}

		public bool Matches(DeletePostCommand command, Post? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.Id.Id) &&
				   request.UserId.EqualsOrdinalIgnoreCase(command.UserId.Id) &&
				   request.User.Matches(command, entity.User) &&
				   request.PostImages.Matches(command, entity.PostImages) &&
				   request.Title == entity.Title &&
				   request.Content == entity.Content &&
				   entity.Summary.Matches(request.Summary) &&
				   request.CreatedAtUtc == entity.CreatedAtUtc &&
				   request.UpdatedAtUtc == entity.UpdatedAtUtc;
		}
	}

	extension(PostImageEventRequest r)
	{
		public bool Matches(AddPostCommand command, PostImage? entity)
		{
			return entity != null &&
				   r.Id.EqualsOrdinalIgnoreCase(entity.Id.Id.Id) &&
				   r.ImageId.EqualsOrdinalIgnoreCase(entity.Id.ImageId) &&
				   command.Images.ContainsUrl(r.Url) &&
				   r.CreatedAtUtc == entity.CreatedAtUtc;
		}

		public bool Matches(UpdatePostCommand command, PostImage? entity)
		{
			return entity != null &&
				   r.Id.EqualsOrdinalIgnoreCase(command.Id.Id) &&
				   r.ImageId.EqualsOrdinalIgnoreCase(entity.Id.ImageId) &&
				   r.Url.EqualsOrdinalIgnoreCase(entity.Url.Value) &&
				   r.CreatedAtUtc == entity.CreatedAtUtc;
		}

		public bool Matches(DeletePostCommand command, PostImage? entity)
		{
			return entity != null &&
				   r.Id.EqualsOrdinalIgnoreCase(command.Id.Id) &&
				   r.ImageId.EqualsOrdinalIgnoreCase(entity.Id.ImageId) &&
				   r.Url.EqualsOrdinalIgnoreCase(entity.Url.Value) &&
				   r.CreatedAtUtc == entity.CreatedAtUtc;
		}
	}

	extension(ICollection<PostImageEventRequest> r)
	{
		public bool Matches(AddPostCommand command, ICollection<PostImage> entities)
		{
			return command.Images.IsEmpty() ||
				   r.MatchesCollectionAndNotEmpty(
					   entities,
					   response => new(new(response.Id), response.ImageId),
					   postImage => postImage.Id,
					   (r, postImage) => r.Matches(command, postImage));
		}

		public bool Matches(UpdatePostCommand command, ICollection<PostImage> entities)
		{
			return r.MatchesCollectionAndNotEmpty(
				entities,
				response => new(new(response.Id), response.ImageId),
				postImage => postImage.Id,
				(r, postImage) => r.Matches(command, postImage));
		}

		public bool Matches(DeletePostCommand command, ICollection<PostImage> entities)
		{
			return r.MatchesCollectionAndNotEmpty(
				entities,
				response => new(new(response.Id), response.ImageId),
				postImage => postImage.Id,
				(r, postImage) => r.Matches(command, postImage));
		}
	}

	extension(UserEventRequest request)
	{
		public bool Matches(AddPostCommand command, User? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.UserId.Id) &&
				   request.Name.EqualsOrdinalIgnoreCase(entity.Name.Value) &&
				   request.Email.EqualsOrdinalIgnoreCase(entity.Email.Value) &&
				   request.FirstName == entity.FirstName &&
				   request.LastName == entity.LastName &&
				   request.ProfileImageUrl == entity.ProfileImageUrl?.Value &&
				   request.CreatedAtUtc == entity.CreatedAtUtc &&
				   request.UpdatedAtUtc == entity.UpdatedAtUtc;
		}

		public bool Matches(UpdatePostCommand command, User? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.UserId.Id) &&
				   request.Name.EqualsOrdinalIgnoreCase(entity.Name.Value) &&
				   request.Email.EqualsOrdinalIgnoreCase(entity.Email.Value) &&
				   request.FirstName == entity.FirstName &&
				   request.LastName == entity.LastName &&
				   request.ProfileImageUrl == entity.ProfileImageUrl?.Value &&
				   request.CreatedAtUtc == entity.CreatedAtUtc &&
				   request.UpdatedAtUtc == entity.UpdatedAtUtc;
		}

		public bool Matches(DeletePostCommand command, User? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.UserId.Id) &&
				   request.Name.EqualsOrdinalIgnoreCase(entity.Name.Value) &&
				   request.Email.EqualsOrdinalIgnoreCase(entity.Email.Value) &&
				   request.FirstName == entity.FirstName &&
				   request.LastName == entity.LastName &&
				   request.ProfileImageUrl == entity.ProfileImageUrl?.Value &&
				   request.CreatedAtUtc == entity.CreatedAtUtc &&
				   request.UpdatedAtUtc == entity.UpdatedAtUtc;
		}
	}

	extension(PostResponse? response)
	{
		public bool Matches(GetPostByIdQuery query, Post post)
		{
			return response.MatchesFull(query.CurrentUser.Id, post);
		}
	}

	extension(PostCollectionResponse response)
	{
		public bool MatchesFull<TQuery>(
		TQuery request,
		Func<PostResponse, Post, bool> matches,
		Func<Post, bool> matchesFilter,
		User user,
		ICollection<Post> posts)
		where TQuery : ICurrentUserableQuery, IPaginatableQuery<PostsPaginationQuery>
		{
			return response.MatchesCollectionResponse(request.Pagination, posts.Count(matchesFilter)) &&
				   response.User.MatchesFull(user) &&
				   response.Posts.MatchesCollectionAndNotEmpty(request.Pagination,
													posts,
													response => response.Id,
													post => post.Id,
													matches,
													matchesFilter);
		}

		public bool MatchesFull<TQuery>(
			TQuery request,
			Func<PostResponse, Post, bool> matches,
			Func<Post, bool> matchesFilter,
			User user,
			ICollection<Post> posts,
			ISortEnumTermTransformer<Post> termTransformer)
			where TQuery : ICurrentUserableQuery, IPaginatableQuery<PostsPaginationQuery>
		{
			return response.MatchesCollectionResponse(request.Pagination, posts.Count(matchesFilter)) &&
				   response.User.MatchesFull(user) &&
				   response.Posts.MatchesSortedCollection(request.Pagination,
														  posts,
														  matches,
														  termTransformer,
														  matchesFilter);
		}

		public bool MatchesWithoutUser<TQuery>(
			TQuery request,
			Func<PostResponse, Post, bool> matches,
			Func<Post, bool> matchesFilter,
			ICollection<Post> posts)
			where TQuery : ICurrentUserableQuery, IPaginatableQuery<PostsPaginationQuery>
		{
			return response.MatchesCollectionResponse(request.Pagination, posts.Count(matchesFilter)) &&
				   response.User == null &&
				   response.Posts.MatchesCollectionAndNotEmpty(request.Pagination,
													posts,
													response => response.Id,
													post => post.Id,
													matches,
													matchesFilter);
		}

		public bool MatchesWithoutUser<TQuery>(
			TQuery request,
			Func<PostResponse, Post, bool> matches,
			Func<Post, bool> matchesFilter,
			ICollection<Post> posts,
			ISortEnumTermTransformer<Post> termTransformer)
			where TQuery : ICurrentUserableQuery, IPaginatableQuery<PostsPaginationQuery>
		{
			return response.MatchesCollectionResponse(request.Pagination, posts.Count(matchesFilter)) &&
				   response.User == null &&
				   response.Posts.MatchesSortedCollection(request.Pagination,
														  posts,
														  matches,
														  termTransformer,
														  matchesFilter);
		}

		public bool Matches(
		GetAllPostsQuery query,
		ICollection<Post> posts)
		{
			return response.MatchesWithoutUser(
					   query,
					   (response, post) => response.MatchesFull(query.CurrentUser.Id, post),
					   post => post.MatchesFilter(query.Filter),
					   posts);
		}

		public bool Matches(
			GetAllPostsQuery query,
			ICollection<Post> posts,
			ISortEnumTermTransformer<Post> termTransformer)
		{
			return response.MatchesWithoutUser(
					   query,
					   (response, post) => response.MatchesFull(query.CurrentUser.Id, post),
					   post => post.MatchesFilter(query.Filter),
					   posts,
					   termTransformer);
		}

		public bool Matches(
		GetAllPostsForUserQuery query,
		User user,
		ICollection<Post> posts)
		{
			return response.MatchesFull(
					   query,
					   (response, post) => response.MatchesWithoutUser(query.CurrentUser.Id, post),
					   post => post.MatchesFilter(query.Filter),
					   user,
					   posts);
		}

		public bool Matches(
			GetAllPostsForUserQuery query,
			User user,
			ICollection<Post> posts,
			ISortEnumTermTransformer<Post> termTransformer)
		{
			return response.MatchesFull(
					   query,
					   (response, post) => response.MatchesWithoutUser(query.CurrentUser.Id, post),
					   post => post.MatchesFilter(query.Filter),
					   user,
					   posts,
					   termTransformer);
		}
	}

	extension(PostAddedNotificationRequest p)
	{
		public bool Matches(AddPostCommand command, Post post)
		{
			return p.Post.Matches(command, post);
		}
	}

	extension(PostUpdatedNotificationRequest p)
	{
		public bool Matches(UpdatePostCommand command, Post post)
		{
			return p.Post.Matches(command, post);
		}
	}

	extension(PostDeletedNotificationRequest p)
	{
		public bool Matches(DeletePostCommand command, Post post)
		{
			return p.Post.Matches(command, post);
		}
	}

	extension(PostNotificationRequest request)
	{
		public bool Matches(AddPostCommand command, Post? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(entity.Id.Id) &&
				   request.UserId.EqualsOrdinalIgnoreCase(command.UserId.Id) &&
				   request.User.Matches(command, entity.User) &&
				   request.PostImages.Matches(command, entity.PostImages.To(command)) &&
				   request.Title == command.Title &&
				   request.Content == command.Content &&
				   request.Summary == entity.GetSummary(command) &&
				   request.CreatedAtUtc == entity.CreatedAtUtc &&
				   request.UpdatedAtUtc == entity.UpdatedAtUtc;
		}

		public bool Matches(UpdatePostCommand command, Post? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.Id.Id) &&
				   request.UserId.EqualsOrdinalIgnoreCase(command.UserId.Id) &&
				   request.User.Matches(command, entity.User) &&
				   request.PostImages.Matches(command, entity.PostImages) &&
				   request.Title == command.Title &&
				   request.Content == command.Content &&
				   request.Summary == entity.GetSummary(command) &&
				   request.CreatedAtUtc == entity.CreatedAtUtc &&
				   request.UpdatedAtUtc == entity.UpdatedAtUtc;
		}

		public bool Matches(DeletePostCommand command, Post? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.Id.Id) &&
				   request.UserId.EqualsOrdinalIgnoreCase(command.UserId.Id) &&
				   request.User.Matches(command, entity.User) &&
				   request.PostImages.Matches(command, entity.PostImages) &&
				   request.Title == entity.Title &&
				   request.Content == entity.Content &&
				   entity.Summary.Matches(request.Summary) &&
				   request.CreatedAtUtc == entity.CreatedAtUtc &&
				   request.UpdatedAtUtc == entity.UpdatedAtUtc;
		}
	}

	extension(PostImageNotificationRequest r)
	{
		public bool Matches(AddPostCommand command, PostImage? entity)
		{
			return entity != null &&
				   r.Id.EqualsOrdinalIgnoreCase(entity.Id.Id.Id) &&
				   r.ImageId.EqualsOrdinalIgnoreCase(entity.Id.ImageId) &&
				   command.Images.ContainsUrl(r.Url) &&
				   r.CreatedAtUtc == entity.CreatedAtUtc;
		}

		public bool Matches(UpdatePostCommand command, PostImage? entity)
		{
			return entity != null &&
				   r.Id.EqualsOrdinalIgnoreCase(command.Id.Id) &&
				   r.ImageId.EqualsOrdinalIgnoreCase(entity.Id.ImageId) &&
				   r.Url.EqualsOrdinalIgnoreCase(entity.Url.Value) &&
				   r.CreatedAtUtc == entity.CreatedAtUtc;
		}

		public bool Matches(DeletePostCommand command, PostImage? entity)
		{
			return entity != null &&
				   r.Id.EqualsOrdinalIgnoreCase(command.Id.Id) &&
				   r.ImageId.EqualsOrdinalIgnoreCase(entity.Id.ImageId) &&
				   r.Url.EqualsOrdinalIgnoreCase(entity.Url.Value) &&
				   r.CreatedAtUtc == entity.CreatedAtUtc;
		}
	}

	extension(ICollection<PostImageNotificationRequest> r)
	{
		public bool Matches(AddPostCommand command, ICollection<PostImage> entities)
		{
			return command.Images.IsEmpty() ||
				   r.MatchesCollectionAndNotEmpty(
					   entities,
					   response => new(new(response.Id), response.ImageId),
					   postImage => postImage.Id,
					   (r, postImage) => r.Matches(command, postImage));
		}

		public bool Matches(UpdatePostCommand command, ICollection<PostImage> entities)
		{
			return r.MatchesCollectionAndNotEmpty(
				entities,
				response => new(new(response.Id), response.ImageId),
				postImage => postImage.Id,
				(r, postImage) => r.Matches(command, postImage));
		}

		public bool Matches(DeletePostCommand command, ICollection<PostImage> entities)
		{
			return r.MatchesCollectionAndNotEmpty(
				entities,
				response => new(new(response.Id), response.ImageId),
				postImage => postImage.Id,
				(r, postImage) => r.Matches(command, postImage));
		}
	}

	extension(UserNotificationRequest request)
	{
		public bool Matches(AddPostCommand command, User? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.UserId.Id) &&
				   request.Name.EqualsOrdinalIgnoreCase(entity.Name.Value) &&
				   request.Email.EqualsOrdinalIgnoreCase(entity.Email.Value) &&
				   request.FirstName == entity.FirstName &&
				   request.LastName == entity.LastName &&
				   request.ProfileImageUrl == entity.ProfileImageUrl?.Value &&
				   request.CreatedAtUtc == entity.CreatedAtUtc &&
				   request.UpdatedAtUtc == entity.UpdatedAtUtc;
		}

		public bool Matches(UpdatePostCommand command, User? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.UserId.Id) &&
				   request.Name.EqualsOrdinalIgnoreCase(entity.Name.Value) &&
				   request.Email.EqualsOrdinalIgnoreCase(entity.Email.Value) &&
				   request.FirstName == entity.FirstName &&
				   request.LastName == entity.LastName &&
				   request.ProfileImageUrl == entity.ProfileImageUrl?.Value &&
				   request.CreatedAtUtc == entity.CreatedAtUtc &&
				   request.UpdatedAtUtc == entity.UpdatedAtUtc;
		}

		public bool Matches(DeletePostCommand command, User? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.UserId.Id) &&
				   request.Name.EqualsOrdinalIgnoreCase(entity.Name.Value) &&
				   request.Email.EqualsOrdinalIgnoreCase(entity.Email.Value) &&
				   request.FirstName == entity.FirstName &&
				   request.LastName == entity.LastName &&
				   request.ProfileImageUrl == entity.ProfileImageUrl?.Value &&
				   request.CreatedAtUtc == entity.CreatedAtUtc &&
				   request.UpdatedAtUtc == entity.UpdatedAtUtc;
		}
	}
}
