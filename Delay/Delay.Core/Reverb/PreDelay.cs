using System;
using System.Collections.Generic;
using System.Text;

namespace Delay.Core.Reverb;

public class PreDelay
{
    private readonly float[] _buffer;
    private int _pos;
    private int _delaySamples;

    public PreDelay(int maxDelaySamples)
    {
        if (maxDelaySamples < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxDelaySamples));
        }

        _buffer = new float[maxDelaySamples + 1];
    }

    public int DelaySamples
    {
        get { return _delaySamples; }

        set
        {
            if (value < 0 || value >= _buffer.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }

            _delaySamples = value;
        }
    }

    public float ProcessSample(float input)
    {
        _buffer[_pos] = input;

        int readPos = _pos - _delaySamples;

        if (readPos < 0)
        {
            readPos += _buffer.Length;
        }

        float output = _buffer[readPos];

        _pos++;

        if (_pos == _buffer.Length)
        {
            _pos = 0;
        }

        return output;
    }
}