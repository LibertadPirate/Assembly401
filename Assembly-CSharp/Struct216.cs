using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000AE2 RID: 2786
[BurstCompile]
public struct Struct216 : IJobParallelFor
{
	// Token: 0x06005932 RID: 22834 RVA: 0x001B396D File Offset: 0x001B1B6D
	public float method_0(float thickness)
	{
		thickness = math.max(0f, thickness);
		return math.clamp(math.exp(-this.absorptionPerUnit * thickness), 0f, 1f);
	}

	// Token: 0x06005933 RID: 22835 RVA: 0x003EB9A4 File Offset: 0x003E9BA4
	public void Execute(int index)
	{
		RaycastHit raycastHit = this.listenerToSourceHits[index];
		RaycastHit raycastHit2 = this.sourceToListenerHits[index];
		float3 @float = this.rayStartPoints[index];
		GStruct106 value = GStruct106.NoPath;
		bool flag = raycastHit.colliderInstanceID != 0 && raycastHit.distance < this.maxDistance;
		bool flag2 = raycastHit2.colliderInstanceID != 0 && raycastHit2.distance < this.maxDistance;
		if (!flag && !flag2)
		{
			value = GStruct106.ClearPath;
		}
		else if (flag != flag2)
		{
			value = GStruct106.NoPath;
		}
		else if (raycastHit.colliderInstanceID != raycastHit2.colliderInstanceID)
		{
			value = GStruct106.NoPath;
		}
		else
		{
			float num = math.distance(raycastHit.point, raycastHit2.point);
			if (num >= this.maxThicknessThreshold)
			{
				value = GStruct106.NoPath;
			}
			else
			{
				float remainingEnergy = 1f;
				if (num >= this.minThicknessThreshold)
				{
					remainingEnergy = this.method_0(num);
				}
				value.RemainingEnergy = remainingEnergy;
				value.TotalThickness = num;
				value.PathPotentiallyValid = true;
			}
		}
		this.pathResults[index] = value;
	}

	// Token: 0x04004EB9 RID: 20153
	[NonSerialized]
	public const float Float_0 = 0f;

	// Token: 0x04004EBA RID: 20154
	[NonSerialized]
	public const float Float_1 = 0f;

	// Token: 0x04004EBB RID: 20155
	[NonSerialized]
	public const float Float_2 = 1f;

	// Token: 0x04004EBC RID: 20156
	[NonSerialized]
	public const int Int_0 = 0;

	// Token: 0x04004EBD RID: 20157
	[ReadOnly]
	public NativeArray<RaycastHit> listenerToSourceHits;

	// Token: 0x04004EBE RID: 20158
	[ReadOnly]
	public NativeArray<RaycastHit> sourceToListenerHits;

	// Token: 0x04004EBF RID: 20159
	[ReadOnly]
	public float3 ListenerPosition;

	// Token: 0x04004EC0 RID: 20160
	[ReadOnly]
	public float3 sourcePosition;

	// Token: 0x04004EC1 RID: 20161
	[ReadOnly]
	public NativeArray<float3> rayStartPoints;

	// Token: 0x04004EC2 RID: 20162
	[ReadOnly]
	public float absorptionPerUnit;

	// Token: 0x04004EC3 RID: 20163
	[ReadOnly]
	public float minEnergyThreshold;

	// Token: 0x04004EC4 RID: 20164
	[ReadOnly]
	public float minThicknessThreshold;

	// Token: 0x04004EC5 RID: 20165
	[ReadOnly]
	public float maxThicknessThreshold;

	// Token: 0x04004EC6 RID: 20166
	[ReadOnly]
	public float maxDistance;

	// Token: 0x04004EC7 RID: 20167
	[WriteOnly]
	public NativeArray<GStruct106> pathResults;
}
