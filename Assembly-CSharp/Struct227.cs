using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000B7F RID: 2943
[BurstCompile]
public struct Struct227 : IJobParallelFor
{
	// Token: 0x06005C4F RID: 23631 RVA: 0x003F2D94 File Offset: 0x003F0F94
	public void Execute(int index)
	{
		Vector3 vector = Class823.smethod_2(this.listenerPos, this.lineStarts[index], this.lineEnds[index]);
		this.calculatedClosestPoints[index] = vector;
		this.calculatedSqrDistances[index] = (double)Vector3.SqrMagnitude(vector - this.listenerPos);
	}

	// Token: 0x0400519E RID: 20894
	[ReadOnly]
	public Vector3 listenerPos;

	// Token: 0x0400519F RID: 20895
	[ReadOnly]
	public NativeArray<Vector3> lineStarts;

	// Token: 0x040051A0 RID: 20896
	[ReadOnly]
	public NativeArray<Vector3> lineEnds;

	// Token: 0x040051A1 RID: 20897
	[WriteOnly]
	public NativeArray<Vector3> calculatedClosestPoints;

	// Token: 0x040051A2 RID: 20898
	[WriteOnly]
	public NativeArray<double> calculatedSqrDistances;
}
