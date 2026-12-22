using Microsoft.AspNetCore.SignalR;

namespace server.hubs;

// SignalR hides the message of every exception except HubException, so a player only saw
// "An unexpected error occurred". Pass on the rule violations that the modules report on purpose.
internal sealed class HubErrorFilter : IHubFilter
{
    public async ValueTask<object?> InvokeMethodAsync(
        HubInvocationContext invocationContext,
        Func<HubInvocationContext, ValueTask<object?>> next)
    {
        try
        {
            return await next(invocationContext);
        }
        catch (Exception exception) when (Describe(exception) is { } message)
        {
            throw new HubException(message);
        }
    }

    // Exact types only: subclasses such as ObjectDisposedException are server faults, not player mistakes.
    internal static string? Describe(Exception exception)
    {
        var type = exception.GetType();
        if (type == typeof(ArgumentNullException))
            return "Dữ liệu gửi lên không hợp lệ.";
        if (type == typeof(ArgumentException) || type == typeof(ArgumentOutOfRangeException))
            return exception.Message.Split(" (Parameter '")[0];
        return type == typeof(InvalidOperationException) ||
               type == typeof(KeyNotFoundException) ||
               type == typeof(UnauthorizedAccessException)
            ? exception.Message
            : null;
    }
}
