using System;
using UnityEngine;

// Token: 0x02000C0F RID: 3087
public abstract class GClass1244
{
	// Token: 0x06005F6E RID: 24430 RVA: 0x003FD20C File Offset: 0x003FB40C
	public static float GetWorldSpaceBoundSizeY(this LODGroup group)
	{
		float num = 0f;
		LOD[] lods = group.GetLODs();
		for (int i = 0; i < lods.Length; i++)
		{
			foreach (Renderer renderer in lods[i].renderers)
			{
				if (!(renderer == null))
				{
					num = Mathf.Max(num, renderer.bounds.size.y);
				}
			}
		}
		return num;
	}

	// Token: 0x06005F6F RID: 24431 RVA: 0x003FD280 File Offset: 0x003FB480
	public static float GetWorldSpaceSize(this LODGroup group)
	{
		Vector3 lossyScale = group.transform.lossyScale;
		return Mathf.Max(Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.y)), Mathf.Abs(lossyScale.z)) * group.size;
	}

	// Token: 0x06005F70 RID: 24432 RVA: 0x003FD2CC File Offset: 0x003FB4CC
	public static bool IsVisibleByCamera(Vector3 camPos, Vector3 objPos, float fieldOfView, float worldSize, float relativeSwitchHeight, float lodBias)
	{
		float magnitude = (objPos - camPos).magnitude;
		float num = GClass1244.DistanceToRelativeHeight(fieldOfView, magnitude, worldSize) * lodBias;
		return relativeSwitchHeight > num;
	}

	// Token: 0x06005F71 RID: 24433 RVA: 0x001B7BAD File Offset: 0x001B5DAD
	public static float CalculateFOVHalfAngle(float fieldOfView)
	{
		return Mathf.Tan(0.017453292f * fieldOfView * 0.5f);
	}

	// Token: 0x06005F72 RID: 24434 RVA: 0x001B7BC1 File Offset: 0x001B5DC1
	public static float DistanceToRelativeHeight(float fieldOfView, float distance, float size)
	{
		return size * 0.5f / (distance * GClass1244.CalculateFOVHalfAngle(fieldOfView));
	}

	// Token: 0x06005F73 RID: 24435 RVA: 0x001B7BD3 File Offset: 0x001B5DD3
	public static float CalculateScreenRelativeMetric(float fieldOfView)
	{
		return 2f * GClass1244.CalculateFOVHalfAngle(fieldOfView);
	}

	// Token: 0x06005F74 RID: 24436 RVA: 0x003FD2FC File Offset: 0x003FB4FC
	public static float CalculatePerspectiveDistance(Vector3 objPosition, Vector3 camPosition, float sqrScreenRelativeMetric)
	{
		return Mathf.Sqrt((objPosition - camPosition).sqrMagnitude * sqrScreenRelativeMetric);
	}
}
