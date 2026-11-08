namespace Delay.Core
{
    public class DelayEngine
    {
        private float[] _leftBuffer;
        private float[] _rightBuffer;
        private int _pos;
        private float _mix;
        private float _feedback;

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

            int bufferLength = sampleRate * delayMs / 1000;

            if (bufferLength < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(bufferLength));
            }

            _leftBuffer = new float[bufferLength];
            _rightBuffer = new float[bufferLength];
            _pos = 0;
            _mix = mix;
            _feedback = feedback;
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

        public (float Left, float Right) ProcessSample(float inputLeft, float inputRight)
        { 
            float outputLeft = (_leftBuffer[_pos] * _mix) + inputLeft * (1 - _mix);
            float outputRight = (_rightBuffer[_pos] * _mix) + inputRight * (1 - _mix);

            _leftBuffer[_pos] = inputLeft + (_leftBuffer[_pos] * _feedback);
            _rightBuffer[_pos] = inputRight + (_rightBuffer[_pos] * _feedback);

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
