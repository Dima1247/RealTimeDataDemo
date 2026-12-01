using System.Runtime.CompilerServices;

namespace RealTimeDataDemo.Core.Events;

public sealed class DomainEventStream(int capacity)
{
    private readonly Lock _lock = new();
    private readonly LinkedList<DomainEventEnvelope> _history = new();
    private TaskCompletionSource _signal = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private long _lastId;
    private readonly int _capacity = capacity > 0
        ? capacity
        : throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than zero.");

    public long Append(OrderDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);

        TaskCompletionSource release;
        long id;

        lock (_lock)
        {
            id = ++_lastId;
            _history.AddLast(new DomainEventEnvelope(id, domainEvent));
            if (_history.Count > _capacity)
            {
                _history.RemoveFirst();
            }

            release = _signal;
            _signal = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        }

        release.TrySetResult();
        return id;
    }

    public async IAsyncEnumerable<DomainEventEnvelope> Subscribe(
        long? lastEventId,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        long cursor;
        lock (_lock)
        {
            cursor = lastEventId ?? _lastId;
        }

        while (!cancellationToken.IsCancellationRequested)
        {
            List<DomainEventEnvelope> pending;
            Task wait;

            lock (_lock)
            {
                pending = _history.Where(item => item.Id > cursor).ToList();
                if (pending.Count > 0)
                {
                    cursor = pending[^1].Id;
                }

                wait = _signal.Task;
            }

            foreach (var item in pending)
            {
                yield return item;
            }

            if (pending.Count == 0)
            {
                await wait.WaitAsync(cancellationToken);
            }
        }
    }
}
