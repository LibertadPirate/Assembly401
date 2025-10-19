using System;
using UnityEngine;

// Token: 0x02000694 RID: 1684
public abstract class GClass823
{
	// Token: 0x060037DF RID: 14303 RVA: 0x0019BF92 File Offset: 0x0019A192
	public static void CalculateFrustumPlanesNonAlloc(Camera camera, Plane[] planes)
	{
		GeometryUtility.CalculateFrustumPlanes(camera.projectionMatrix * camera.worldToCameraMatrix, planes);
	}

	// Token: 0x060037E0 RID: 14304 RVA: 0x0019BFAB File Offset: 0x0019A1AB
	public static Plane[] CalculateFrustumPlanesNonAlloc(Camera camera)
	{
		GClass823.CalculateFrustumPlanesNonAlloc(camera, GClass823.Plane_0);
		return GClass823.Plane_0;
	}

	// Token: 0x060037E1 RID: 14305 RVA: 0x0019BFBD File Offset: 0x0019A1BD
	public static Plane[] CalculateFrustumPlanesNonAlloc(Matrix4x4 worldToProjectionMatrix)
	{
		GeometryUtility.CalculateFrustumPlanes(worldToProjectionMatrix, GClass823.Plane_0);
		return GClass823.Plane_0;
	}

	// Token: 0x060037E2 RID: 14306 RVA: 0x0034B6E8 File Offset: 0x003498E8
	public static void ConvertBoundsToPlanesNonAlloc(Bounds bounds, Quaternion rotation, bool normalsIn, Plane[] planes)
	{
		Vector3 vector = bounds.min;
		Vector3 vector2 = bounds.max;
		vector = vector.RotateAroundPivot(bounds.center, rotation);
		vector2 = vector2.RotateAroundPivot(bounds.center, rotation);
		float num = (float)(normalsIn ? 1 : -1);
		planes[0] = new Plane(rotation * (num * Vector3.forward), vector);
		planes[1] = new Plane(rotation * (num * Vector3.up), vector);
		planes[2] = new Plane(rotation * (num * Vector3.right), vector);
		num *= -1f;
		planes[3] = new Plane(rotation * (num * Vector3.forward), vector2);
		planes[4] = new Plane(rotation * (num * Vector3.up), vector2);
		planes[5] = new Plane(rotation * (num * Vector3.right), vector2);
	}

	// Token: 0x060037E3 RID: 14307 RVA: 0x0019BFCF File Offset: 0x0019A1CF
	public static bool IsIntersectsNonAlloc(Bounds bounds, Quaternion rotation, Bounds objectBounds, Plane[] planes)
	{
		GClass823.ConvertBoundsToPlanesNonAlloc(bounds, rotation, true, planes);
		return GeometryUtility.TestPlanesAABB(planes, objectBounds);
	}

	// Token: 0x060037E4 RID: 14308 RVA: 0x0019BFE1 File Offset: 0x0019A1E1
	public static bool IsIntersectsNonAlloc(Bounds bounds, Quaternion rotation, Bounds objectBounds)
	{
		return GClass823.IsIntersectsNonAlloc(bounds, rotation, objectBounds, GClass823.Plane_0);
	}

	// Token: 0x04002BFD RID: 11261
	[NonSerialized]
	public static Action<Plane[], Matrix4x4> Action_0;

	// Token: 0x04002BFE RID: 11262
	[NonSerialized]
	public static Plane[] Plane_0 = new Plane[6];
}
