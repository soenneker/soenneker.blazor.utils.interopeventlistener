using System;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Blazor.Utils.EventListeningInterop.Abstract;

namespace Soenneker.Blazor.Utils.InteropEventListener.Tests;

internal sealed class FailOnceInterop : IEventListeningInterop
{
    public TaskCompletionSource? PendingFailure { get; set; }

    public int CallCount { get; private set; }

    public ValueTask AddEventListener(string functionName, string elementId, string eventName, object dotNetCallback,
        CancellationToken cancellationToken = default)
    {
        CallCount++;

        if (CallCount == 1 && PendingFailure is not null)
            return new ValueTask(PendingFailure.Task);

        return CallCount == 1
            ? ValueTask.FromException(new InvalidOperationException("Registration failed."))
            : ValueTask.CompletedTask;
    }
}
