using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000AD3 RID: 2771
[BurstCompile]
public struct GStruct97 : IJob
{
	// Token: 0x06005915 RID: 22805 RVA: 0x003E9CAC File Offset: 0x003E7EAC
	public void Execute()
	{
		GStruct103 value = default(GStruct103);
		bool foundDirectPathClearThisBatch = false;
		if (this.directSpherecastCommandIndex != -1 && this.directSpherecastCommandIndex < this.previousStepSphereHits.Length)
		{
			foundDirectPathClearThisBatch = (this.previousStepSphereHits[this.directSpherecastCommandIndex].colliderInstanceID == 0);
		}
		value.foundDirectPathClearThisBatch = foundDirectPathClearThisBatch;
		GStruct104 gstruct = this.findShortestResult[0];
		GStruct104 gstruct2 = this.initialBestOverallResult;
		GStruct104 gstruct3 = this.initialBestReflectedResult;
		if (gstruct.found)
		{
			if (gstruct.pathLength < gstruct2.pathLength && gstruct.energy >= this.minReflectionEnergyThreshold)
			{
				gstruct2 = gstruct;
			}
			if (math.abs(gstruct.pathLength - math.distance(this.sourcePosition, this.listenerPosition)) >= 0.01f && gstruct.pathLength < gstruct3.pathLength && gstruct.energy >= this.minReflectionEnergyThreshold)
			{
				gstruct3 = gstruct;
			}
		}
		value.bestOverallDataSoFar = gstruct2;
		value.bestReflectedDataSoFar = gstruct3;
		int num = 0;
		for (int i = 0; i < this.rayStates.Length; i++)
		{
			GStruct105 gstruct4 = this.rayStates[i];
			int x = -1;
			int y = -1;
			if (gstruct4.isActive)
			{
				int raySegmentCommandIndex = gstruct4.raySegmentCommandIndex;
				if (raySegmentCommandIndex != -1 && num < this.maxCommandBufferSize && raySegmentCommandIndex < this.scheduledSpherecastCommands.Length)
				{
					this.outputSpherecastCommands[num] = this.scheduledSpherecastCommands[raySegmentCommandIndex];
					x = num++;
				}
				int listenerCheckSphereCommandIndex = gstruct4.listenerCheckSphereCommandIndex;
				if (listenerCheckSphereCommandIndex != -1 && num < this.maxCommandBufferSize && listenerCheckSphereCommandIndex < this.scheduledSpherecastCommands.Length)
				{
					this.outputSpherecastCommands[num] = this.scheduledSpherecastCommands[listenerCheckSphereCommandIndex];
					y = num++;
				}
			}
			this.outputCommandIndicesMap[i] = new int2(x, y);
		}
		for (int j = num; j < this.maxCommandBufferSize; j++)
		{
			this.outputSpherecastCommands[j] = default(SpherecastCommand);
		}
		this.outputBatchProcessing[0] = value;
	}

	// Token: 0x04004E20 RID: 20000
	[NonSerialized]
	public const float Float_0 = 0.01f;

	// Token: 0x04004E21 RID: 20001
	[NonSerialized]
	public const int Int_0 = -1;

	// Token: 0x04004E22 RID: 20002
	[ReadOnly]
	public NativeArray<GStruct104> findShortestResult;

	// Token: 0x04004E23 RID: 20003
	[ReadOnly]
	public NativeArray<RaycastHit> previousStepSphereHits;

	// Token: 0x04004E24 RID: 20004
	[ReadOnly]
	public int directSpherecastCommandIndex;

	// Token: 0x04004E25 RID: 20005
	[ReadOnly]
	public float3 sourcePosition;

	// Token: 0x04004E26 RID: 20006
	[ReadOnly]
	public float3 listenerPosition;

	// Token: 0x04004E27 RID: 20007
	[ReadOnly]
	public float MaxDistance;

	// Token: 0x04004E28 RID: 20008
	[ReadOnly]
	public NativeArray<GStruct105> rayStates;

	// Token: 0x04004E29 RID: 20009
	[ReadOnly]
	public int maxCommandBufferSize;

	// Token: 0x04004E2A RID: 20010
	[ReadOnly]
	public float minReflectionEnergyThreshold;

	// Token: 0x04004E2B RID: 20011
	[ReadOnly]
	public GStruct104 initialBestOverallResult;

	// Token: 0x04004E2C RID: 20012
	[ReadOnly]
	public GStruct104 initialBestReflectedResult;

	// Token: 0x04004E2D RID: 20013
	[ReadOnly]
	public NativeArray<SpherecastCommand> scheduledSpherecastCommands;

	// Token: 0x04004E2E RID: 20014
	[WriteOnly]
	public NativeArray<SpherecastCommand> outputSpherecastCommands;

	// Token: 0x04004E2F RID: 20015
	[WriteOnly]
	public NativeArray<int2> outputCommandIndicesMap;

	// Token: 0x04004E30 RID: 20016
	[WriteOnly]
	public NativeArray<GStruct103> outputBatchProcessing;
}
