using FluentValidation;
using MediatR;

namespace ChatFreeCore.Infrastructure.Behaviors;

public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validator) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IBaseRequest
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // pre
        var context = new ValidationContext<TRequest>(request);

        var faliures = validator
            .Select(x => x.Validate(context))
            .SelectMany(x => x.Errors)
            .Where(s => s != null)
            .ToList();

        if (faliures.Count != 0)
        {
            // it not prefer to throw an exception instead of return TResponse
            // не предпочитаю выдавать исключение вместо возврата TResponse
            throw new ValidationException(faliures);
        }
        // next();

        return await next();
        // post
    }
}