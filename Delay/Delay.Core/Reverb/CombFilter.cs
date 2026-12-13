using System;
using System.Collections.Generic;
using System.Text;

namespace Delay.Core.Reverb;

public class CombFilter
{
    private readonly float[] _buffer;
    private readonly float _feedback;
    private readonly float _damping;

    private int _pos;
    private float _filtered;

    public CombFilter(int delaySamples, float feedback, float damping)
    {
        if (delaySamples < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(delaySamples));
        }

        if (!float.IsFinite(feedback) || feedback < 0f || feedback >= 1f)
        {
            throw new ArgumentOutOfRangeException(nameof(feedback));
        }

        if (!float.IsFinite(damping) || damping < 0f || damping >= 1f)
        {
            throw new ArgumentOutOfRangeException(nameof(damping));
        }

        _buffer = new float[delaySamples];

        _feedback = feedback;
        _damping = damping;
    }

    public float ProcessSample(float input)
    {
        float delayed = _buffer[_pos];

        _filtered = delayed * (1f - _damping)
                  + _filtered * _damping;

        _buffer[_pos] = input + _filtered * _feedback;

        _pos++;

        if (_pos >= _buffer.Length)
        {
            _pos = 0;
        }

        return delayed;
    }
}