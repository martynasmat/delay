namespace Delay.Core
{
    public class DelayEngine
    {
        private float[] _leftBuffer;
        private float[] _rightBuffer;
        private int _pos;
        private float _mix;
        private float _feedback;
        public const int MaxDelayMs = 2000;
        private readonly int _sampleRate;
        private int _delayMs;
        private int _delaySamples;
        private float _drive;

        public DelayEngine(int sampleRate, int delayMs, float mix, float feedback)
        {
            if (delayMs <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(delayMs));
            }

            if (sampleRate < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(sampleRate));
            }

            if (mix < 0f || mix > 1f || float.IsNaN(mix)) {
                throw new ArgumentOutOfRangeException(nameof(mix));
            }

            if (feedback < 0f || feedback > 0.95f || float.IsNaN(feedback))
            {
                throw new ArgumentOutOfRangeException(nameof(feedback));
            }


            int bufferLength = sampleRate * MaxDelayMs / 1000 + 1;
            if (bufferLength < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(bufferLength));
            }
            _leftBuffer = new float[bufferLength];
            _rightBuffer = new float[bufferLength];
            _pos = 0;
            _mix = mix;
            _feedback = feedback;
            _sampleRate = sampleRate;
            DelayMs = delayMs;

        }

        public void SetSyncedDelay(double ms)
        {
            double clampedMs = Math.Clamp(ms, 1, MaxDelayMs);

            _delaySamples = Math.Max(
                1,
                (int)Math.Round(_sampleRate * clampedMs / 1000.0)
            );
        }

        public int DelayMs
        {
            get { return _delayMs; }

            set
            {
                if (value < 1 || value > MaxDelayMs)
                {
                    throw new ArgumentOutOfRangeException(nameof(value));
                }

                _delayMs = value;
                _delaySamples = Math.Max(1, (int)(_sampleRate * value / 1000));
            }
        }
        public float Mix
        {
            get { return _mix; }

            set
            {
                if (value < 0f || value > 1f || float.IsNaN(value))
                {
                    throw new ArgumentOutOfRangeException(nameof(value));
                }

                _mix = value;
            }
        }

        public float Feedback
        {
            get { return _feedback; }

            set
            {
                if (value < 0f || value > 0.95f || float.IsNaN(value))
                {
                    throw new ArgumentOutOfRangeException(nameof(value));
                }

                _feedback = value;
            }
        }

        public float Drive
        {
            get { return _drive; }

            set
            {
                if (!float.IsFinite(value) || value < 0f || value > 1f)
                {
                    throw new ArgumentOutOfRangeException(nameof(value));
                }

                _drive = value;
            }
        }

        private float Distort(float sample)
        {
            if (_drive == 0f)
            {
                return sample;
            }

            float gain = 1f + 9f * _drive;

            float clipped = MathF.Tanh(sample * gain);

            return sample + _drive * (clipped - sample);
        }

        public (float Left, float Right) ProcessSample(float inputLeft, float inputRight)
        {
            int readPos = _pos - _delaySamples;
            if (readPos < 0)
            {
                readPos += _leftBuffer.Length;
            }

            float delayedLeft = _leftBuffer[readPos];
            float delayedRight = _rightBuffer[readPos];

            float distortedLeft = Distort(delayedLeft);
            float distortedRight = Distort(delayedRight);

            float outputLeft = distortedLeft * _mix + inputLeft * (1 - _mix);
            float outputRight = distortedRight * _mix + inputRight * (1 - _mix);

            _leftBuffer[_pos] = inputLeft + (_leftBuffer[readPos] * _feedback);
            _rightBuffer[_pos] = inputRight + (_rightBuffer[readPos] * _feedback);

            _pos++;

            if (_pos >= _leftBuffer.Length)
            {
                _pos = 0;
            }

            return (outputLeft, outputRight);
        }

        public void ProcessBlock(
            ReadOnlySpan<float> leftInput,
            ReadOnlySpan<float> rightInput,
            Span<float> leftOutput,
            Span<float> rightOutput)
        {
            if (leftInput.Length != rightInput.Length ||
                leftInput.Length != leftOutput.Length ||
                leftInput.Length != rightOutput.Length)
            {
                throw new ArgumentException("Array length not equal");
            }

            for (int i = 0; i < leftInput.Length; i++)
            {
                var processOutput = ProcessSample(leftInput[i], rightInput[i]);
                leftOutput[i] = processOutput.Left;
                rightOutput[i] = processOutput.Right; 
            }
        }
    }
}
