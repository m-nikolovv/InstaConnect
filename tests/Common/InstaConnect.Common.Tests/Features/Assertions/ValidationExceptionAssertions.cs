using InstaConnect.Common.Domain.Features.Exceptions.Exceptions;
using InstaConnect.Common.Domain.Features.Exceptions.Utilities;

namespace InstaConnect.Common.Tests.Features.Assertions;

public static class ValidationExceptionAssertions
{
	extension(Func<Task> func)
	{
		public async Task ShouldThrowInvalidValidationExceptionAsync<TRequest, TValue>(
			TRequest request,
			Expression<Func<TRequest, TValue>> propertyExpression,
			IMessageTransformer<TValue> messageTransformer,
			CancellationToken cancellationToken)
		{
			var exception = await func.GetExceptionAsync<InvalidValidationException>(cancellationToken);

			exception.ShouldSatisfy(e => e.Matches(
				CommonExceptionErrorMessages.GetInvalidValidation(),
				messageTransformer.Transform(propertyExpression, propertyExpression.Compile()(request))));
		}
	}
}
