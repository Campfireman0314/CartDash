using System;

namespace CartDash.Audio;

public sealed class AudioTraceBuffer
{
    private readonly AudioTraceRecord[] _records;
    private int _nextIndex;
    private int _count;
    private ulong _sequence;

    public AudioTraceBuffer(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity));
        _records = new AudioTraceRecord[capacity];
    }

    public int Count => _count;
    public int Capacity => _records.Length;

    public void Write(AudioTraceKind kind, AudioSourceId sourceId = default, AudioCueId cueId = default, float value = 0.0f, bool succeeded = true)
    {
        _records[_nextIndex] = new AudioTraceRecord(++_sequence, kind, sourceId, cueId, value, succeeded);
        _nextIndex = (_nextIndex + 1) % _records.Length;
        _count = Math.Min(_count + 1, _records.Length);
    }

    public int CopyTo(Span<AudioTraceRecord> destination)
    {
        int copyCount = Math.Min(destination.Length, _count);
        int first = (_nextIndex - _count + _records.Length) % _records.Length;
        int skip = _count - copyCount;
        for (int index = 0; index < copyCount; index++)
            destination[index] = _records[(first + skip + index) % _records.Length];
        return copyCount;
    }
}
