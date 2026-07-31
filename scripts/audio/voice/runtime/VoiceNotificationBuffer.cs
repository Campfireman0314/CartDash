using System;

namespace CartDash.Audio.Voice;

internal sealed class VoiceNotificationBuffer
{
    private readonly VoiceRuntimeNotification[] _notifications;
    private int _readIndex;
    private int _writeIndex;
    private int _count;

    public VoiceNotificationBuffer(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity));
        _notifications = new VoiceRuntimeNotification[capacity];
    }

    public bool Write(in VoiceRuntimeNotification notification)
    {
        if (_count == _notifications.Length)
            return false;
        _notifications[_writeIndex] = notification;
        _writeIndex = (_writeIndex + 1) % _notifications.Length;
        _count++;
        return true;
    }

    public int DrainTo(Span<VoiceRuntimeNotification> destination)
    {
        int count = Math.Min(destination.Length, _count);
        for (int index = 0; index < count; index++)
        {
            destination[index] = _notifications[_readIndex];
            _readIndex = (_readIndex + 1) % _notifications.Length;
        }
        _count -= count;
        return count;
    }

    public void Clear()
    {
        _readIndex = 0;
        _writeIndex = 0;
        _count = 0;
    }
}

