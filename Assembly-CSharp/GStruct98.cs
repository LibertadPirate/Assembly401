using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000AD4 RID: 2772
[BurstCompile]
public struct GStruct98 : IJob
{
	// Token: 0x06005916 RID: 22806 RVA: 0x003E9ECC File Offset: 0x003E80CC
	public void Execute()
	{
		float num = float.MaxValue;
		int num2 = -1;
		for (int i = 0; i < this.rayMinPathLengths.Length; i++)
		{
			if (this.rayEndStatuses[i] == 1)
			{
				float num3 = this.rayMinPathLengths[i];
				if (num3 < num)
				{
					num = num3;
					num2 = i;
				}
			}
		}
		GStruct104 gstruct = default(GStruct104);
		gstruct.found = false;
		gstruct.pathPoints = default(FixedList128Bytes<GStruct101>);
		if (num2 != -1)
		{
			gstruct.found = true;
			gstruct.pathLength = num;
			gstruct.energy = this.rayEnergies[num2];
			gstruct.rayIndex = num2;
			for (int j = 0; j < this.rayPathPointInfos.Length; j++)
			{
				GStruct101 gstruct2 = this.rayPathPointInfos[j];
				if (gstruct2.rayIndex == num2 && gstruct.pathPoints.Length < gstruct.pathPoints.Capacity)
				{
					gstruct.pathPoints.Add(gstruct2);
				}
			}
		}
		GStruct103 value = default(GStruct103);
		bool foundDirectPathClearThisBatch = false;
		if (this.directSpherecastCommandIndex >= 0 && this.directSpherecastCommandIndex < this.previousStepSphereHits.Length)
		{
			foundDirectPathClearThisBatch = (this.previousStepSphereHits[this.directSpherecastCommandIndex].colliderInstanceID == 0);
		}
		value.foundDirectPathClearThisBatch = foundDirectPathClearThisBatch;
		GStruct104 gstruct3 = this.initialBestOverallResult;
		GStruct104 gstruct4 = this.initialBestReflectedResult;
		if (gstruct.found)
		{
			if (gstruct.pathLength < gstruct3.pathLength && gstruct.energy >= this.minReflectionEnergyThreshold)
			{
				gstruct3 = gstruct;
			}
			if (math.abs(gstruct.pathLength - math.distance(this.sourcePosition, this.listenerPosition)) >= 0.01f && gstruct.pathLength < gstruct4.pathLength && gstruct.energy >= this.minReflectionEnergyThreshold)
			{
				gstruct4 = gstruct;
			}
		}
		value.bestOverallDataSoFar = gstruct3;
		value.bestReflectedDataSoFar = gstruct4;
		this.outputBatchProcessing[0] = value;
		int num4 = 0;
		for (int k = 0; k < this.rayStates.Length; k++)
		{
			GStruct105 gstruct5 = this.rayStates[k];
			int x = -1;
			int y = -1;
			if (gstruct5.isActive)
			{
				int raySegmentCommandIndex = gstruct5.raySegmentCommandIndex;
				if (raySegmentCommandIndex >= 0 && num4 < this.maxCommandBufferSize && raySegmentCommandIndex < this.scheduledSpherecastCommands.Length)
				{
					this.outputSpherecastCommands[num4] = this.scheduledSpherecastCommands[raySegmentCommandIndex];
					x = num4++;
				}
				int listenerCheckSphereCommandIndex = gstruct5.listenerCheckSphereCommandIndex;
				if (listenerCheckSphereCommandIndex >= 0 && num4 < this.maxCommandBufferSize && listenerCheckSphereCommandIndex < this.scheduledSpherecastCommands.Length)
				{
					this.outputSpherecastCommands[num4] = this.scheduledSpherecastCommands[listenerCheckSphereCommandIndex];
					y = num4++;
				}
			}
			this.outputCommandIndicesMap[k] = new int2(x, y);
		}
		for (int l = num4; l < this.maxCommandBufferSize; l++)
		{
			this.outputSpherecastCommands[l] = default(SpherecastCommand);
		}
	}

	// Token: 0x04004E31 RID: 20017
	[ReadOnly]
	public NativeArray<float> rayMinPathLengths;

	// Token: 0x04004E32 RID: 20018
	[ReadOnly]
	public NativeArray<float> rayEnergies;

	// Token: 0x04004E33 RID: 20019
	[ReadOnly]
	public NativeList<GStruct101> rayPathPointInfos;

	// Token: 0x04004E34 RID: 20020
	[ReadOnly]
	public NativeArray<byte> rayEndStatuses;

	// Token: 0x04004E35 RID: 20021
	[ReadOnly]
	public GStruct104 initialBestOverallResult;

	// Token: 0x04004E36 RID: 20022
	[ReadOnly]
	public GStruct104 initialBestReflectedResult;

	// Token: 0x04004E37 RID: 20023
	[ReadOnly]
	public NativeArray<RaycastHit> previousStepSphereHits;

	// Token: 0x04004E38 RID: 20024
	[ReadOnly]
	public int directSpherecastCommandIndex;

	// Token: 0x04004E39 RID: 20025
	[ReadOnly]
	public float3 sourcePosition;

	// Token: 0x04004E3A RID: 20026
	[ReadOnly]
	public float3 listenerPosition;

	// Token: 0x04004E3B RID: 20027
	[ReadOnly]
	public float minReflectionEnergyThreshold;

	// Token: 0x04004E3C RID: 20028
	[ReadOnly]
	public NativeArray<SpherecastCommand> scheduledSpherecastCommands;

	// Token: 0x04004E3D RID: 20029
	[ReadOnly]
	public NativeArray<GStruct105> rayStates;

	// Token: 0x04004E3E RID: 20030
	[ReadOnly]
	public int maxCommandBufferSize;

	// Token: 0x04004E3F RID: 20031
	[WriteOnly]
	public NativeArray<SpherecastCommand> outputSpherecastCommands;

	// Token: 0x04004E40 RID: 20032
	[WriteOnly]
	public NativeArray<int2> outputCommandIndicesMap;

	// Token: 0x04004E41 RID: 20033
	[WriteOnly]
	public NativeArray<GStruct103> outputBatchProcessing;
}
