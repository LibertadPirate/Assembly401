using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

// Token: 0x02000A95 RID: 2709
[BurstCompile(OptimizeFor = OptimizeFor.Performance, FloatMode = FloatMode.Fast)]
public struct Struct205 : IJob
{
	// Token: 0x060056F9 RID: 22265 RVA: 0x003E1E5C File Offset: 0x003E005C
	public void Execute()
	{
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		for (int i = 0; i < this.lowerCostsLength; i++)
		{
			float num3 = this.lowerCosts[i];
			float num4 = this.lowerDistances[i];
			if (num3 < num - 0.01f)
			{
				num = num3;
				num2 = num4;
			}
			else if (math.abs(num3 - num) <= 0.01f && num4 < num2)
			{
				num2 = num4;
			}
		}
		this.bestCost[0] = num;
		this.bestDistance[0] = num2;
	}

	// Token: 0x04004C8E RID: 19598
	[ReadOnly]
	public NativeArray<float> lowerCosts;

	// Token: 0x04004C8F RID: 19599
	[ReadOnly]
	public NativeArray<float> lowerDistances;

	// Token: 0x04004C90 RID: 19600
	public NativeArray<float> bestCost;

	// Token: 0x04004C91 RID: 19601
	public NativeArray<float> bestDistance;

	// Token: 0x04004C92 RID: 19602
	[ReadOnly]
	public int lowerCostsLength;
}
