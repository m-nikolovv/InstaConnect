namespace InstaConnect.Follows.Presentation.Tests.Features.Follows.Builders;

public class DeleteCurrentFollowApiRequestBuilderFactory
{
	public DeleteCurrentFollowApiRequestBuilder Create(Follow follow)
	{
		return new(follow);
	}
}
