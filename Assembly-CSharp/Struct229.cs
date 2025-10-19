using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000B81 RID: 2945
[BurstCompile]
public struct Struct229 : IJob
{
	// Token: 0x06005C51 RID: 23633 RVA: 0x003F2E8C File Offset: 0x003F108C
	public void Execute()
	{
		double num = double.MaxValue;
		Vector3 vector = Vector3.zero;
		float num2 = this.calculationRadius * this.calculationRadius;
		for (int i = 0; i < this.calculatedClosestPoints.Length; i++)
		{
			if (this.calculatedSqrDistances[i] < num)
			{
				num = this.calculatedSqrDistances[i];
				vector = this.calculatedClosestPoints[i];
			}
		}
		double num3 = Math.Sqrt((double)Vector3.SqrMagnitude(this.totalDirection[0]));
		double closestDistance = Math.Sqrt(num);
		double averageSpread;
		Vector3 averageDirection;
		if (num3 > 5E-324)
		{
			averageSpread = num3 / this.totalWeight[0];
			averageDirection = this.totalDirection[0] / (float)num3;
		}
		else if (num < (double)num2)
		{
			averageSpread = 1.0;
			averageDirection = vector;
		}
		else
		{
			averageSpread = 0.0;
			averageDirection = vector;
		}
		this.result[0] = new Struct225
		{
			closestPoint = vector,
			averageDirection = averageDirection,
			closestDistance = closestDistance,
			averageSpread = averageSpread,
			withinRange = this.withinRange[0],
			isInside = (this.crossingNumber[0] % 2 == 1)
		};
	}

	// Token: 0x040051AB RID: 20907
	[ReadOnly]
	public NativeArray<Vector3> calculatedClosestPoints;

	// Token: 0x040051AC RID: 20908
	[ReadOnly]
	public NativeArray<double> calculatedSqrDistances;

	// Token: 0x040051AD RID: 20909
	[ReadOnly]
	public NativeArray<Vector3> totalDirection;

	// Token: 0x040051AE RID: 20910
	[ReadOnly]
	public NativeArray<double> totalWeight;

	// Token: 0x040051AF RID: 20911
	[ReadOnly]
	public float calculationRadius;

	// Token: 0x040051B0 RID: 20912
	[ReadOnly]
	public NativeArray<bool> withinRange;

	// Token: 0x040051B1 RID: 20913
	[ReadOnly]
	public NativeArray<int> crossingNumber;

	// Token: 0x040051B2 RID: 20914
	[WriteOnly]
	public NativeArray<Struct225> result;
}
