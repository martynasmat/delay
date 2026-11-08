using Delay.Core;

var engine = new DelayEngine(1000, 3, 0.5f, 0.5f);

float[] leftInput = {1f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f};
float[] rightInput = new float[leftInput.Length];

float[] leftOutput = new float[leftInput.Length];
float[] rightOutput = new float[rightInput.Length];

engine.ProcessBlock(leftInput, rightInput, leftOutput, rightOutput);

Console.WriteLine();

for (int i = 0; i < leftOutput.Length; i++)
{
    Console.WriteLine((leftOutput[i], rightOutput[i]));
}
