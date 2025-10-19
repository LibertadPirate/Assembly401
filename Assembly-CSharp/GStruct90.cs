using System;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000AC9 RID: 2761
public struct GStruct90
{
	// Token: 0x17000CE1 RID: 3297
	// (get) Token: 0x060058F6 RID: 22774 RVA: 0x003E8C58 File Offset: 0x003E6E58
	public static GStruct90 NoPath
	{
		get
		{
			return new GStruct90
			{
				pathLength = float.MaxValue,
				diffractionPoint = Vector3.zero,
				energyFactor = 0f,
				isDirectPath = false
			};
		}
	}

	// Token: 0x060058F7 RID: 22775 RVA: 0x003E8C9C File Offset: 0x003E6E9C
	public static GStruct90 DirectPath(float directDistance, float3 endPoint)
	{
		return new GStruct90
		{
			pathLength = directDistance,
			diffractionPoint = endPoint,
			energyFactor = 1f,
			isDirectPath = true
		};
	}

	// Token: 0x17000CE2 RID: 3298
	// (get) Token: 0x060058F8 RID: 22776 RVA: 0x001B38BE File Offset: 0x001B1ABE
	public bool FoundPath
	{
		get
		{
			return this.pathLength < float.MaxValue;
		}
	}

	// Token: 0x04004DB6 RID: 19894
	public float pathLength;

	// Token: 0x04004DB7 RID: 19895
	public Vector3 diffractionPoint;

	// Token: 0x04004DB8 RID: 19896
	public float energyFactor;

	// Token: 0x04004DB9 RID: 19897
	public bool isDirectPath;
}
