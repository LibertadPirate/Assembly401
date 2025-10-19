using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000ACF RID: 2767
[BurstCompile]
public struct GStruct95 : IJob
{
	// Token: 0x06005909 RID: 22793 RVA: 0x003E9848 File Offset: 0x003E7A48
	public float method_0(float3 edgePoint, float3 source, float3 listener)
	{
		if (math.distancesq(edgePoint, source) >= 0.0001f && math.distancesq(listener, edgePoint) >= 0.0001f)
		{
			float3 x = math.normalize(edgePoint - source);
			float3 y = math.normalize(listener - edgePoint);
			return math.pow(math.saturate((math.dot(x, y) + 1f) * 0.5f), 1.5f);
		}
		return 0f;
	}

	// Token: 0x0600590A RID: 22794 RVA: 0x003E98B4 File Offset: 0x003E7AB4
	public void Execute()
	{
		float num = float.MaxValue;
		float3 @float = float3.zero;
		float energyFactor = 0f;
		bool flag = false;
		if (!this.candidateCount.IsCreated || !this.checkResult.IsCreated || !this.validationRayHits.IsCreated || !this.validationRayCommands.IsCreated || !this.candidateEdgePoints.IsCreated || !this.result.IsCreated)
		{
			if (this.result.IsCreated)
			{
				this.result[0] = GStruct90.NoPath;
			}
			return;
		}
		GStruct91 gstruct = this.checkResult[0];
		if (!gstruct.needsEdgeSearch)
		{
			this.result[0] = GStruct90.DirectPath(gstruct.directDistance, this.listenerPos);
			return;
		}
		int num2 = this.candidateCount[0];
		float num3 = gstruct.directDistance * this.maxDiffractionPathFactor;
		int num4 = num2 * 2;
		if (num4 > this.validationRayHits.Length || num4 > this.validationRayCommands.Length)
		{
			this.result[0] = GStruct90.NoPath;
			return;
		}
		for (int i = 0; i < num2; i++)
		{
			int num5 = i * 2;
			int index = num5 + 1;
			bool flag2 = this.validationRayCommands[num5].distance > 0f;
			bool flag3 = this.validationRayCommands[index].distance > 0f;
			if (((flag2 && this.validationRayHits[num5].colliderInstanceID == 0) & (flag3 && this.validationRayHits[index].colliderInstanceID == 0)) && i < this.candidateEdgePoints.Length)
			{
				float3 float2 = this.candidateEdgePoints[i];
				float num6 = math.distance(this.sourcePos, float2) + math.distance(float2, this.listenerPos);
				if (num6 <= num3 && num6 < num)
				{
					num = num6;
					@float = float2;
					energyFactor = this.method_0(@float, this.sourcePos, this.listenerPos);
					flag = true;
				}
			}
		}
		if (flag)
		{
			this.result[0] = new GStruct90
			{
				pathLength = num,
				diffractionPoint = @float,
				energyFactor = energyFactor
			};
			return;
		}
		this.result[0] = GStruct90.NoPath;
	}

	// Token: 0x04004E06 RID: 19974
	[NonSerialized]
	public const int Int_0 = 2;

	// Token: 0x04004E07 RID: 19975
	[NonSerialized]
	public const float Float_0 = 0.0001f;

	// Token: 0x04004E08 RID: 19976
	[NonSerialized]
	public const float Float_1 = 1.5f;

	// Token: 0x04004E09 RID: 19977
	[NonSerialized]
	public const float Float_2 = 1f;

	// Token: 0x04004E0A RID: 19978
	[NonSerialized]
	public const float Float_3 = 0.5f;

	// Token: 0x04004E0B RID: 19979
	[NonSerialized]
	public const int Int_1 = 0;

	// Token: 0x04004E0C RID: 19980
	[ReadOnly]
	public NativeArray<RaycastHit> validationRayHits;

	// Token: 0x04004E0D RID: 19981
	[ReadOnly]
	public NativeArray<RaycastCommand> validationRayCommands;

	// Token: 0x04004E0E RID: 19982
	[ReadOnly]
	public NativeList<float3> candidateEdgePoints;

	// Token: 0x04004E0F RID: 19983
	[ReadOnly]
	public NativeArray<int> candidateCount;

	// Token: 0x04004E10 RID: 19984
	[ReadOnly]
	public float3 sourcePos;

	// Token: 0x04004E11 RID: 19985
	[ReadOnly]
	public float3 listenerPos;

	// Token: 0x04004E12 RID: 19986
	[ReadOnly]
	public NativeArray<GStruct91> checkResult;

	// Token: 0x04004E13 RID: 19987
	[ReadOnly]
	public float maxDiffractionPathFactor;

	// Token: 0x04004E14 RID: 19988
	[WriteOnly]
	public NativeArray<GStruct90> result;
}
