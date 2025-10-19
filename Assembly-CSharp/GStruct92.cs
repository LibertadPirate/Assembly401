using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000ACC RID: 2764
[BurstCompile]
public struct GStruct92 : IJobParallelFor
{
	// Token: 0x06005905 RID: 22789 RVA: 0x003E9394 File Offset: 0x003E7594
	public void method_0(float3 forward, out float3 right, out float3 up)
	{
		forward = math.normalizesafe(forward, default(float3));
		float3 x = (math.abs(forward.y) < 0.99f) ? new float3(0f, 1f, 0f) : new float3(1f, 0f, 0f);
		right = math.normalizesafe(math.cross(x, forward), default(float3));
		if (math.lengthsq(right) < 0.001f)
		{
			right = math.normalizesafe(math.cross(new float3(0f, 0f, 1f), forward), default(float3));
		}
		if (math.lengthsq(right) < 0.001f)
		{
			right = new float3(1f, 0f, 0f);
		}
		up = math.normalizesafe(math.cross(forward, right), default(float3));
		if (math.lengthsq(up) < 0.001f)
		{
			up = math.normalizesafe(math.cross(right, forward), default(float3));
		}
	}

	// Token: 0x06005906 RID: 22790 RVA: 0x003E94CC File Offset: 0x003E76CC
	public void Execute(int index)
	{
		GStruct91 gstruct = this.checkResult[0];
		float x = (float)index / (float)this.edgeSearchRayCount * 6.2831855f;
		for (int i = 0; i < 2; i++)
		{
			float3 v = (i == 0) ? gstruct.sourceHitPoint : gstruct.listenerHitPoint;
			float3 forward = math.normalizesafe((i == 0) ? gstruct.sourceHitNormal : gstruct.listenerHitNormal, default(float3));
			float3 lhs;
			float3 lhs2;
			this.method_0(forward, out lhs, out lhs2);
			float3 v2 = math.normalize(lhs * math.cos(x) + lhs2 * math.sin(x));
			int index2 = i * this.edgeSearchRayCount + index;
			this.edgeSearchRayCommands[index2] = new RaycastCommand(v, v2, this.queryParams, this.edgeSearchRayLength);
		}
	}

	// Token: 0x04004DEB RID: 19947
	[NonSerialized]
	public const int Int_0 = 2;

	// Token: 0x04004DEC RID: 19948
	[NonSerialized]
	public const float Float_0 = 0.99f;

	// Token: 0x04004DED RID: 19949
	[NonSerialized]
	public const float Float_1 = 0.001f;

	// Token: 0x04004DEE RID: 19950
	[NonSerialized]
	public const float Float_2 = 6.2831855f;

	// Token: 0x04004DEF RID: 19951
	[NonSerialized]
	public const int Int_1 = 0;

	// Token: 0x04004DF0 RID: 19952
	[ReadOnly]
	public NativeArray<GStruct91> checkResult;

	// Token: 0x04004DF1 RID: 19953
	[ReadOnly]
	public QueryParameters queryParams;

	// Token: 0x04004DF2 RID: 19954
	[ReadOnly]
	public int edgeSearchRayCount;

	// Token: 0x04004DF3 RID: 19955
	[ReadOnly]
	public float edgeSearchRayLength;

	// Token: 0x04004DF4 RID: 19956
	[WriteOnly]
	[NativeDisableParallelForRestriction]
	public NativeArray<RaycastCommand> edgeSearchRayCommands;
}
