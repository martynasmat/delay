using System;
using System.Collections.Generic;
using System.Text;

namespace Delay.Core.Reverb;

public class AllPassFilter
{
    private readonly float[] _buffer;
    private readonly float _gain;

    private int _pos;

    public AllPassFilter(int delaySamples, float gain)
    {
        if (delaySamples < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(delaySamples));
        }

        if (!float.IsFinite(gain) || MathF.Abs(gain) >= 1f)
        {
            throw new ArgumentOutOfRangeException(nameof(gain));
        }

        _buffer = new float[delaySamples];
        _gain = gain;
    }

    public float ProcessSample(float input)
    {
        float delayed = _buffer[_pos];

        float output = delayed - _gain * input;

        _buffer[_pos] = input + _gain * output;

        _pos++;

        if (_pos >= _buffer.Length)
        {
            _pos = 0;
        }

        return output;
    }
}