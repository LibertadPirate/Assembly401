using System;
using Audio.SpatialSystem.Data;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000B45 RID: 2885
[BurstCompile]
public struct Struct217 : IJobParallelFor
{
	// Token: 0x06005B5E RID: 23390 RVA: 0x001B53FF File Offset: 0x001B35FF
	public void Execute(int index)
	{
		this.DistancesToListener[index] = Vector3.Distance(this.ListenerPosition, this.PortalsData[index].position);
	}

	// Token: 0x040050AD RID: 20653
	[ReadOnly]
	public Vector3 ListenerPosition;

	// Token: 0x040050AE RID: 20654
	[ReadOnly]
	public NativeArray<PortalData> PortalsData;

	// Token: 0x040050AF RID: 20655
	[WriteOnly]
	public NativeArray<float> DistancesToListener;
}
