using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000ACE RID: 2766
[BurstCompile]
public struct GStruct94 : IJob
{
	// Token: 0x06005908 RID: 22792 RVA: 0x003E970C File Offset: 0x003E790C
	public void Execute()
	{
		RaycastHit raycastHit = this.hits[0];
		RaycastHit raycastHit2 = this.hits[1];
		if (raycastHit.colliderInstanceID == 0 | raycastHit2.colliderInstanceID == 0)
		{
			this.checkResult[0] = new GStruct91
			{
				needsEdgeSearch = false
			};
			return;
		}
		float3 sourceHitPoint = raycastHit.point;
		float3 listenerHitPoint = raycastHit2.point;
		float3 sourceHitNormal = raycastHit.normal;
		float3 listenerHitNormal = raycastHit2.normal;
		int colliderInstanceID = raycastHit.colliderInstanceID;
		int colliderInstanceID2 = raycastHit2.colliderInstanceID;
		this.checkResult[0] = new GStruct91
		{
			needsEdgeSearch = true,
			sourceHitPoint = sourceHitPoint,
			listenerHitPoint = listenerHitPoint,
			sourceHitNormal = sourceHitNormal,
			listenerHitNormal = listenerHitNormal,
			sourceHitColliderId = colliderInstanceID,
			listenerHitColliderId = colliderInstanceID2,
			sourceToHitDist = raycastHit.distance,
			listenerToHitDist = raycastHit2.distance,
			dirSl = this.sourceToListenerDirection,
			dirLs = this.listenerToSourceDirection,
			directDistance = this.directDistance
		};
	}

	// Token: 0x04004DFE RID: 19966
	[NonSerialized]
	public const int Int_0 = 0;

	// Token: 0x04004DFF RID: 19967
	[NonSerialized]
	public const int Int_1 = 1;

	// Token: 0x04004E00 RID: 19968
	[NonSerialized]
	public const int Int_2 = 0;

	// Token: 0x04004E01 RID: 19969
	[ReadOnly]
	public NativeArray<RaycastHit> hits;

	// Token: 0x04004E02 RID: 19970
	[ReadOnly]
	public float3 sourceToListenerDirection;

	// Token: 0x04004E03 RID: 19971
	[ReadOnly]
	public float3 listenerToSourceDirection;

	// Token: 0x04004E04 RID: 19972
	[ReadOnly]
	public float directDistance;

	// Token: 0x04004E05 RID: 19973
	[WriteOnly]
	public NativeArray<GStruct91> checkResult;
}
