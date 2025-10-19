using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000B7E RID: 2942
[BurstCompile]
public struct Struct226 : IJobParallelFor
{
	// Token: 0x06005C4E RID: 23630 RVA: 0x003F2CDC File Offset: 0x003F0EDC
	public void Execute(int index)
	{
		Vector3 vector = this.points[index];
		Vector3 vector2 = this.points[(index + 1) % this.points.Length];
		if (vector.z > this.targetPoint.z != vector2.z > this.targetPoint.z && this.targetPoint.x < (vector2.x - vector.x) * (this.targetPoint.z - vector.z) / (vector2.z - vector.z) + vector.x)
		{
			int num = this.crossingNumber[0];
			this.crossingNumber[0] = num + 1;
		}
	}

	// Token: 0x0400519B RID: 20891
	[ReadOnly]
	public Vector3 targetPoint;

	// Token: 0x0400519C RID: 20892
	[ReadOnly]
	public NativeArray<Vector3> points;

	// Token: 0x0400519D RID: 20893
	[NativeDisableParallelForRestriction]
	public NativeArray<int> crossingNumber;
}
