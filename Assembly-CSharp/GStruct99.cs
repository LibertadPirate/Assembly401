using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

// Token: 0x02000AD5 RID: 2773
[BurstCompile]
public struct GStruct99 : IJob
{
	// Token: 0x06005917 RID: 22807 RVA: 0x003EA1DC File Offset: 0x003E83DC
	public void Execute()
	{
		float num = float.MaxValue;
		int num2 = -1;
		for (int i = 0; i < this.rayMinPathLengths.Length; i++)
		{
			if (this.rayEndStatuses[i] == 1 && this.rayMinPathLengths[i] < num)
			{
				num = this.rayMinPathLengths[i];
				num2 = i;
			}
		}
		GStruct104 value = default(GStruct104);
		value.found = false;
		value.pathPoints = default(FixedList128Bytes<GStruct101>);
		if (num2 != -1)
		{
			value.pathLength = num;
			value.energy = this.rayEnergies[num2];
			value.rayIndex = num2;
			value.found = true;
			for (int j = 0; j < this.rayPathPointInfos.Length; j++)
			{
				if (this.rayPathPointInfos[j].rayIndex == num2 && value.pathPoints.Length < value.pathPoints.Capacity)
				{
					GStruct101 gstruct = this.rayPathPointInfos[j];
					value.pathPoints.Add(gstruct);
				}
			}
		}
		this.outputResult[0] = value;
	}

	// Token: 0x04004E42 RID: 20034
	[NonSerialized]
	public const float Float_0 = 3.4028235E+38f;

	// Token: 0x04004E43 RID: 20035
	[NonSerialized]
	public const int Int_0 = -1;

	// Token: 0x04004E44 RID: 20036
	[NonSerialized]
	public const byte Byte_0 = 1;

	// Token: 0x04004E45 RID: 20037
	[ReadOnly]
	public NativeArray<float> rayMinPathLengths;

	// Token: 0x04004E46 RID: 20038
	[ReadOnly]
	public NativeArray<float> rayEnergies;

	// Token: 0x04004E47 RID: 20039
	[ReadOnly]
	public NativeList<GStruct101> rayPathPointInfos;

	// Token: 0x04004E48 RID: 20040
	[ReadOnly]
	public NativeArray<byte> rayEndStatuses;

	// Token: 0x04004E49 RID: 20041
	[WriteOnly]
	public NativeArray<GStruct104> outputResult;
}
