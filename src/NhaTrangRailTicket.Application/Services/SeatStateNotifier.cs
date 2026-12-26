using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Application.Services;

public sealed class SeatStateNotifier(ILogger<SeatStateNotifier> logger)
{
    private readonly ConcurrentDictionary<Subscription, string> _carriageIdBySubscription = new();

    public IDisposable Subscribe(string carriageId, Action<SeatState> onSeatChanged)
    {
        var subscription = new Subscription(this, onSeatChanged);
        _carriageIdBySubscription[subscription] = carriageId;
        return subscription;
    }

    public void Publish(IEnumerable<ChoNgoi> seats)
    {
        foreach (var seat in seats)
        {
            Publish(new SeatState(seat.MaToa, seat.MaCho, seat.TrangThaiCho, seat.GiuTamHetHan));
        }
    }

    private void Publish(SeatState state)
    {
        foreach (var (subscription, carriageId) in _carriageIdBySubscription)
        {
            if (carriageId == state.MaToa)
            {
                NotifySafely(subscription, state);
            }
        }
    }

    private void NotifySafely(Subscription subscription, SeatState state)
    {
        try
        {
            subscription.OnSeatChanged(state);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Không gửi được trạng thái chỗ {MaCho} tới một màn hình đang mở.", state.MaCho);
        }
    }

    private sealed class Subscription(SeatStateNotifier notifier, Action<SeatState> onSeatChanged) : IDisposable
    {
        public Action<SeatState> OnSeatChanged { get; } = onSeatChanged;

        public void Dispose() => notifier._carriageIdBySubscription.TryRemove(this, out _);
    }
}
