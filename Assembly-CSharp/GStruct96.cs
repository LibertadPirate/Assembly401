using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000AD0 RID: 2768
[BurstCompile]
public struct GStruct96 : IJobParallelFor
{
	// Token: 0x0600590B RID: 22795 RVA: 0x003E9B30 File Offset: 0x003E7D30
	public void Execute(int index)
	{
		int num = index * 2;
		if (index >= this.candidateCount[0])
		{
			this.validationRayCommands[num] = default(RaycastCommand);
			this.validationRayCommands[num + 1] = default(RaycastCommand);
			return;
		}
		float3 lhs = this.candidateEdgePoints[index];
		float3 @float = lhs - this.sourcePos;
		float num2 = math.length(@float);
		if (num2 > this.edgeValidationRayOffset)
		{
			float3 v = @float / num2;
			float3 v2 = this.sourcePos;
			float num3 = num2 - this.edgeValidationRayOffset;
			this.validationRayCommands[num] = ((num3 > 0f) ? new RaycastCommand(v2, v, this.queryParams, num3) : default(RaycastCommand));
		}
		else
		{
			this.validationRayCommands[num] = default(RaycastCommand);
		}
		float3 float2 = lhs - this.listenerPos;
		float num4 = math.length(float2);
		if (num4 > this.edgeValidationRayOffset)
		{
			float3 v3 = float2 / num4;
			float3 v4 = this.listenerPos;
			float num5 = num4 - this.edgeValidationRayOffset;
			this.validationRayCommands[num + 1] = ((num5 > 0f) ? new RaycastCommand(v4, v3, this.queryParams, num5) : default(RaycastCommand));
			return;
		}
		this.validationRayCommands[num + 1] = default(RaycastCommand);
	}

	// Token: 0x04004E15 RID: 19989
	[NonSerialized]
	public const int Int_0 = 2;

	// Token: 0x04004E16 RID: 19990
	[NonSerialized]
	public const int Int_1 = 1;

	// Token: 0x04004E17 RID: 19991
	[NonSerialized]
	public const int Int_2 = 0;

	// Token: 0x04004E18 RID: 19992
	[NonSerialized]
	public const float Float_0 = 0f;

	// Token: 0x04004E19 RID: 19993
	[ReadOnly]
	public NativeList<float3> candidateEdgePoints;

	// Token: 0x04004E1A RID: 19994
	[ReadOnly]
	public float3 sourcePos;

	// Token: 0x04004E1B RID: 19995
	[ReadOnly]
	public float3 listenerPos;

	// Token: 0x04004E1C RID: 19996
	[ReadOnly]
	public QueryParameters queryParams;

	// Token: 0x04004E1D RID: 19997
	[ReadOnly]
	public float edgeValidationRayOffset;

	// Token: 0x04004E1E RID: 19998
	[ReadOnly]
	public NativeArray<int> candidateCount;

	// Token: 0x04004E1F RID: 19999
	[WriteOnly]
	[NativeDisableParallelForRestriction]
	public NativeArray<RaycastCommand> validationRayCommands;
}
