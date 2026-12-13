using System;
using System.Collections.Generic;
using System.Text;

namespace Delay.Core.Reverb;
public class ReverbEngine
{
    private readonly PreDelay _preDelay;

    private readonly CombFilter[] _left;
    private readonly CombFilter[] _right;

    private readonly AllPassFilter[] _diffusersLeft;
    private readonly AllPassFilter[] _diffusersRight;
    private readonly int _sampleRate;
    private int _decayMs;

    public ReverbEngine(int sampleRate, int preDelayMs = 20)
    {
        if (sampleRate < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(sampleRate));
        }

        if (preDelayMs < 0 || preDelayMs > 200)
        {
            throw new ArgumentOutOfRangeException(nameof(preDelayMs));
        }

        int Samples(double ms)
        {
            return (int)Math.Round(sampleRate * ms / 1000.0);
        }

        _sampleRate = sampleRate;
        _preDelay = new PreDelay(Math.Max(1, Samples(200)));
        _preDelay.DelaySamples = Samples(preDelayMs);

        CombFilter Comb(double ms)
        {
            return new CombFilter(
                Math.Max(1, Samples(ms)),
                0f,
                0.3f
            );
        }

        AllPassFilter Diffuse(double ms)
        {
            return new AllPassFilter(
                Math.Max(1, Samples(ms)),
                0.5f
            );
        }

        _left =
        [
            Comb(29.7),
            Comb(37.1),
            Comb(41.1),
            Comb(43.7)
        ];

        _right =
        [
            Comb(30.4),
            Comb(37.8),
            Comb(41.8),
            Comb(44.4)
        ];

        _diffusersLeft =
        [
            Diffuse(5.1),
            Diffuse(1.7)
        ];

        _diffusersRight =
        [
            Diffuse(5.4),
            Diffuse(1.9)
        ];

        SetDecay(1500);
    }

    public void SetDecay(int decayMs)
    {
        if (decayMs < 200 || decayMs > 10000)
        {
            throw new ArgumentOutOfRangeException(nameof(decayMs));
        }

        if (_decayMs == decayMs)
        {
            return;
        }

        foreach (CombFilter comb in _left)
        {
            comb.SetDecay(_sampleRate, decayMs);
        }

        foreach (CombFilter comb in _right)
        {
            comb.SetDecay(_sampleRate, decayMs);
        }

        _decayMs = decayMs;
    }

    private static float ProcessChannel(
    float input,
    CombFilter[] combs,
    AllPassFilter[] diffusers)
    {
        float sum = 0f;

        foreach (CombFilter comb in combs)
        {
            sum += comb.ProcessSample(input);
        }

        float wet = sum / combs.Length;

        foreach (AllPassFilter filter in diffusers)
        {
            wet = filter.ProcessSample(wet);
        }

        return wet;
    }

    public (float Left, float Right) ProcessSample(
    float left,
    float right)
    {
        float monoInput = (left + right) * 0.5f;

        float delayedInput = _preDelay.ProcessSample(monoInput);

        float outputLeft = ProcessChannel(
            delayedInput,
            _left,
            _diffusersLeft
        );

        float outputRight = ProcessChannel(
            delayedInput,
            _right,
            _diffusersRight
        );

        return (outputLeft, outputRight);
    }

}
