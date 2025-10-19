using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

// Token: 0x02000AE0 RID: 2784
[BurstCompile]
public struct Struct214 : IJob
{
	// Token: 0x06005930 RID: 22832 RVA: 0x003EB6E8 File Offset: 0x003E98E8
	public void Execute()
	{
		int length = this.rayResults.Length;
		float num = 0f;
		float num2 = 0f;
		bool pathPotentiallyValid = false;
		for (int i = 0; i < length; i++)
		{
			GStruct106 gstruct = this.rayResults[i];
			if (gstruct.PathPotentiallyValid)
			{
				pathPotentiallyValid = true;
			}
			float num3 = gstruct.PathPotentiallyValid ? gstruct.RemainingEnergy : 0f;
			num += num3;
			num2 += num3 * gstruct.TotalThickness;
		}
		float remainingEnergy = math.clamp(num / (float)length, 0f, 1f);
		float totalThickness = (num > 0f) ? (num2 / num) : float.MaxValue;
		this.aggregatedResultBuffer[0] = new GStruct106
		{
			RemainingEnergy = remainingEnergy,
			TotalThickness = totalThickness,
			PathPotentiallyValid = pathPotentiallyValid
		};
	}

	// Token: 0x04004EA9 RID: 20137
	[NonSerialized]
	public const float Float_0 = 0f;

	// Token: 0x04004EAA RID: 20138
	[NonSerialized]
	public const float Float_1 = 1f;

	// Token: 0x04004EAB RID: 20139
	[ReadOnly]
	public NativeArray<GStruct106> rayResults;

	// Token: 0x04004EAC RID: 20140
	[WriteOnly]
	public NativeArray<GStruct106> aggregatedResultBuffer;
}
