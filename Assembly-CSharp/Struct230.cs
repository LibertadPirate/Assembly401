using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000B82 RID: 2946
[BurstCompile]
public struct Struct230 : IJobParallelFor
{
	// Token: 0x06005C52 RID: 23634 RVA: 0x003F2FD8 File Offset: 0x003F11D8
	public void Execute(int index)
	{
		this.calculatedClosestPoints[index] = Vector3.zero;
		this.calculatedSqrDistances[index] = double.MaxValue;
		this.totalWeight[0] = 0.0;
		this.withinRange[0] = false;
		this.totalDirection[0] = Vector3.zero;
		this.crossingNumber[0] = 0;
	}

	// Token: 0x040051B3 RID: 20915
	[WriteOnly]
	public NativeArray<Vector3> calculatedClosestPoints;

	// Token: 0x040051B4 RID: 20916
	[WriteOnly]
	public NativeArray<double> calculatedSqrDistances;

	// Token: 0x040051B5 RID: 20917
	[NativeDisableParallelForRestriction]
	public NativeArray<double> totalWeight;

	// Token: 0x040051B6 RID: 20918
	[NativeDisableParallelForRestriction]
	public NativeArray<bool> withinRange;

	// Token: 0x040051B7 RID: 20919
	[NativeDisableParallelForRestriction]
	public NativeArray<Vector3> totalDirection;

	// Token: 0x040051B8 RID: 20920
	[NativeDisableParallelForRestriction]
	public NativeArray<int> crossingNumber;
}
