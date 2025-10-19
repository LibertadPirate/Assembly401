using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000AE1 RID: 2785
[BurstCompile]
public struct Struct215 : IJob
{
	// Token: 0x06005931 RID: 22833 RVA: 0x003EB7C0 File Offset: 0x003E99C0
	public void Execute()
	{
		float num = 0f;
		float num2 = 0f;
		bool flag = false;
		for (int i = 0; i < this.totalRayCount; i++)
		{
			RaycastHit raycastHit = this.listenerToSourceHits[i];
			RaycastHit raycastHit2 = this.sourceToListenerHits[i];
			GStruct106 gstruct = GStruct106.NoPath;
			bool flag2 = raycastHit.colliderInstanceID != 0 && raycastHit.distance < this.maxDistance;
			bool flag3 = raycastHit2.colliderInstanceID != 0 && raycastHit2.distance < this.maxDistance;
			if (!flag2 && !flag3)
			{
				gstruct = GStruct106.ClearPath;
			}
			else if (flag2 != flag3)
			{
				gstruct = GStruct106.NoPath;
			}
			else if (raycastHit.colliderInstanceID != raycastHit2.colliderInstanceID)
			{
				gstruct = GStruct106.NoPath;
			}
			else
			{
				float num3 = math.distance(raycastHit.point, raycastHit2.point);
				if (num3 >= this.maxThicknessThreshold)
				{
					gstruct = GStruct106.NoPath;
				}
				else
				{
					float remainingEnergy = 1f;
					if (num3 >= this.minThicknessThreshold)
					{
						remainingEnergy = math.clamp(math.exp(-this.absorptionPerUnit * num3), 0f, 1f);
					}
					gstruct.RemainingEnergy = remainingEnergy;
					gstruct.TotalThickness = num3;
					gstruct.PathPotentiallyValid = true;
				}
			}
			flag |= gstruct.PathPotentiallyValid;
			float num4 = gstruct.PathPotentiallyValid ? gstruct.RemainingEnergy : 0f;
			num += num4;
			num2 += num4 * gstruct.TotalThickness;
		}
		float remainingEnergy2 = math.clamp(num / (float)this.totalRayCount, 0f, 1f);
		float totalThickness = (num > 0f) ? (num2 / num) : float.MaxValue;
		this.aggregatedResultBuffer[0] = new GStruct106
		{
			RemainingEnergy = remainingEnergy2,
			TotalThickness = totalThickness,
			PathPotentiallyValid = flag
		};
	}

	// Token: 0x04004EAD RID: 20141
	[ReadOnly]
	public NativeArray<RaycastHit> listenerToSourceHits;

	// Token: 0x04004EAE RID: 20142
	[ReadOnly]
	public NativeArray<RaycastHit> sourceToListenerHits;

	// Token: 0x04004EAF RID: 20143
	[ReadOnly]
	public NativeArray<float3> rayStartPoints;

	// Token: 0x04004EB0 RID: 20144
	[ReadOnly]
	public float3 ListenerPosition;

	// Token: 0x04004EB1 RID: 20145
	[ReadOnly]
	public float3 sourcePosition;

	// Token: 0x04004EB2 RID: 20146
	[ReadOnly]
	public float absorptionPerUnit;

	// Token: 0x04004EB3 RID: 20147
	[ReadOnly]
	public float minEnergyThreshold;

	// Token: 0x04004EB4 RID: 20148
	[ReadOnly]
	public float minThicknessThreshold;

	// Token: 0x04004EB5 RID: 20149
	[ReadOnly]
	public float maxThicknessThreshold;

	// Token: 0x04004EB6 RID: 20150
	[ReadOnly]
	public float maxDistance;

	// Token: 0x04004EB7 RID: 20151
	[ReadOnly]
	public int totalRayCount;

	// Token: 0x04004EB8 RID: 20152
	[WriteOnly]
	public NativeArray<GStruct106> aggregatedResultBuffer;
}
