using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000B80 RID: 2944
[BurstCompile]
public struct Struct228 : IJobParallelFor
{
	// Token: 0x06005C50 RID: 23632 RVA: 0x003F2DF0 File Offset: 0x003F0FF0
	public void Execute(int index)
	{
		if (this.calculatedSqrDistances[index] + 5E-324 < (double)(this.calculationRadius * this.calculationRadius))
		{
			ref NativeArray<Vector3> ptr = ref this.totalDirection;
			double num;
			ptr[0] = ptr[0] + Class823.smethod_0(this.listenerPos, this.lineStarts[index], this.lineEnds[index], this.calculationRadius, out num);
			ref NativeArray<double> ptr2 = ref this.totalWeight;
			ptr2[0] = ptr2[0] + num;
			this.withinRange[0] = true;
		}
	}

	// Token: 0x040051A3 RID: 20899
	[ReadOnly]
	public Vector3 listenerPos;

	// Token: 0x040051A4 RID: 20900
	[ReadOnly]
	public float calculationRadius;

	// Token: 0x040051A5 RID: 20901
	[ReadOnly]
	public NativeArray<Vector3> lineStarts;

	// Token: 0x040051A6 RID: 20902
	[ReadOnly]
	public NativeArray<Vector3> lineEnds;

	// Token: 0x040051A7 RID: 20903
	[ReadOnly]
	public NativeArray<double> calculatedSqrDistances;

	// Token: 0x040051A8 RID: 20904
	[NativeDisableParallelForRestriction]
	public NativeArray<double> totalWeight;

	// Token: 0x040051A9 RID: 20905
	[NativeDisableParallelForRestriction]
	public NativeArray<bool> withinRange;

	// Token: 0x040051AA RID: 20906
	[NativeDisableParallelForRestriction]
	public NativeArray<Vector3> totalDirection;
}
