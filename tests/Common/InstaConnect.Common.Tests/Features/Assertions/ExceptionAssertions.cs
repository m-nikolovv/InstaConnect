using FluentAssertions;

namespace InstaConnect.Common.Tests.Features.Assertions;

public static class ExceptionAssertions
{
	extension(Func<Task> func)
	{
		public async Task<TException> GetExceptionAsync<TException>(CancellationToken cancellationToken)
			where TException : Exception
		{
			var exception = await func.Should().ThrowAsync<TException>();

			return exception.Which;
		}

		public async Task ShouldThrowAsync<TException>(string message, CancellationToken cancellationToken)
			where TException : Exception
		{
			await func.Should().ThrowAsync<TException>().WithMessage(message);
		}
	}
}
