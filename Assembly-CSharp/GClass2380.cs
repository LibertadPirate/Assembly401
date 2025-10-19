using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020012FC RID: 4860
public class GClass2380
{
	// Token: 0x17001738 RID: 5944
	// (get) Token: 0x06009C59 RID: 40025 RVA: 0x001DFB38 File Offset: 0x001DDD38
	// (set) Token: 0x06009C5A RID: 40026 RVA: 0x001DFB40 File Offset: 0x001DDD40
	public Vector3 Position { get; set; }

	// Token: 0x06009C5B RID: 40027 RVA: 0x004D50B8 File Offset: 0x004D32B8
	public void CopyTo(GClass2380 other)
	{
		if (other != null)
		{
			Array.Copy(this.Vector3_1, other.Vector3_1, 8);
			Array.Copy(this.Plane_0, other.Plane_0, 6);
			Array.Copy(this.Vector3_2, other.Vector3_2, 6);
			Array.Copy(this.Vector3_3, other.Vector3_3, 6);
			Array.Copy(this.Float_0, other.Float_0, 6);
			other.Position = this.Position;
			return;
		}
		Debug.LogError("NULL!");
	}

	// Token: 0x06009C5C RID: 40028 RVA: 0x001DFB49 File Offset: 0x001DDD49
	public void GetCorners(Vector3[] outCorners)
	{
		if (outCorners == null || outCorners.Length < 8)
		{
			throw new InvalidOperationException("Destination array is null or too small");
		}
		Array.Copy(this.Vector3_1, outCorners, 8);
	}

	// Token: 0x06009C5D RID: 40029 RVA: 0x001DFB6C File Offset: 0x001DDD6C
	public void GetPlanes(Plane[] outPlanes)
	{
		if (outPlanes == null || outPlanes.Length < 6)
		{
			throw new InvalidOperationException("Destination array is null or too small");
		}
		Array.Copy(this.Plane_0, outPlanes, 6);
	}

	// Token: 0x06009C5E RID: 40030 RVA: 0x001DFB8F File Offset: 0x001DDD8F
	public void Update(Camera camera)
	{
		this.Update(camera, camera.farClipPlane);
	}

	// Token: 0x06009C5F RID: 40031 RVA: 0x004D513C File Offset: 0x004D333C
	public void Update(Camera camera, float farClipPlane)
	{
		Transform transform = camera.transform;
		Vector3 position = transform.position;
		Quaternion rotation = transform.rotation;
		this.Position = position;
		Vector3 vector = rotation * Vector3.forward;
		if (camera.orthographic)
		{
			this.method_0(camera);
		}
		else
		{
			this.method_2(ref position, ref rotation, camera.fieldOfView, camera.nearClipPlane, camera.farClipPlane, camera.aspect);
		}
		this.Plane_0[0] = new Plane(this.Vector3_1[4], this.Vector3_1[1], this.Vector3_1[0]);
		this.Plane_0[1] = new Plane(this.Vector3_1[6], this.Vector3_1[3], this.Vector3_1[2]);
		this.Plane_0[2] = new Plane(this.Vector3_1[7], this.Vector3_1[0], this.Vector3_1[3]);
		this.Plane_0[3] = new Plane(this.Vector3_1[5], this.Vector3_1[2], this.Vector3_1[1]);
		this.Plane_0[4] = new Plane(vector, position + vector * camera.nearClipPlane);
		this.Plane_0[5] = new Plane(-vector, position + vector * farClipPlane);
		for (int i = 0; i < 6; i++)
		{
			Plane plane = this.Plane_0[i];
			Vector3 normal = plane.normal;
			this.Vector3_2[i] = new Vector3(Mathf.Abs(normal.x), Mathf.Abs(normal.y), Mathf.Abs(normal.z));
			this.Vector3_3[i] = normal;
			this.Float_0[i] = plane.distance;
		}
	}

	// Token: 0x06009C60 RID: 40032 RVA: 0x004D5334 File Offset: 0x004D3534
	public void UpdateEx(Vector3 position, Quaternion orientation, bool orthographic, float farClipPlane, float nearClipPlane, float fieldOfView, float aspect, float orthographicSize)
	{
		this.Position = position;
		Vector3 vector = orientation * Vector3.forward;
		if (orthographic)
		{
			this.method_1(position, orientation, farClipPlane, nearClipPlane, orthographicSize, aspect);
		}
		else
		{
			this.method_2(ref position, ref orientation, fieldOfView, nearClipPlane, farClipPlane, aspect);
		}
		this.Plane_0[0] = new Plane(this.Vector3_1[4], this.Vector3_1[1], this.Vector3_1[0]);
		this.Plane_0[1] = new Plane(this.Vector3_1[6], this.Vector3_1[3], this.Vector3_1[2]);
		this.Plane_0[2] = new Plane(this.Vector3_1[7], this.Vector3_1[0], this.Vector3_1[3]);
		this.Plane_0[3] = new Plane(this.Vector3_1[5], this.Vector3_1[2], this.Vector3_1[1]);
		this.Plane_0[4] = new Plane(vector, position + vector * nearClipPlane);
		this.Plane_0[5] = new Plane(-vector, position + vector * farClipPlane);
		for (int i = 0; i < 6; i++)
		{
			Plane plane = this.Plane_0[i];
			Vector3 normal = plane.normal;
			this.Vector3_2[i] = new Vector3(Mathf.Abs(normal.x), Mathf.Abs(normal.y), Mathf.Abs(normal.z));
			this.Vector3_3[i] = normal;
			this.Float_0[i] = plane.distance;
		}
	}

	// Token: 0x06009C61 RID: 40033 RVA: 0x004D5504 File Offset: 0x004D3704
	public void Update(Vector3 position, Quaternion orientation, float fov, float nearClipPlane, float farClipPlane, float aspect)
	{
		this.Position = position;
		this.method_2(ref position, ref orientation, fov, nearClipPlane, farClipPlane, aspect);
		Vector3 vector = orientation * Vector3.forward;
		this.Plane_0[0] = new Plane(this.Vector3_1[4], this.Vector3_1[1], this.Vector3_1[0]);
		this.Plane_0[1] = new Plane(this.Vector3_1[6], this.Vector3_1[3], this.Vector3_1[2]);
		this.Plane_0[2] = new Plane(this.Vector3_1[7], this.Vector3_1[0], this.Vector3_1[3]);
		this.Plane_0[3] = new Plane(this.Vector3_1[5], this.Vector3_1[2], this.Vector3_1[1]);
		this.Plane_0[4] = new Plane(vector, position + vector * nearClipPlane);
		this.Plane_0[5] = new Plane(-vector, position + vector * farClipPlane);
		for (int i = 0; i < 6; i++)
		{
			Plane plane = this.Plane_0[i];
			Vector3 normal = plane.normal;
			this.Vector3_2[i] = new Vector3(Mathf.Abs(normal.x), Mathf.Abs(normal.y), Mathf.Abs(normal.z));
			this.Vector3_3[i] = normal;
			this.Float_0[i] = plane.distance;
		}
	}

	// Token: 0x06009C62 RID: 40034 RVA: 0x004D56C0 File Offset: 0x004D38C0
	public bool Contains(ref Vector3 point)
	{
		for (int i = 0; i < 6; i++)
		{
			Vector3 vector = this.Vector3_3[i];
			float num = this.Float_0[i];
			if (vector.x * point.x + vector.y * point.y + vector.z * point.z + num < 0f)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06009C63 RID: 40035 RVA: 0x004D5724 File Offset: 0x004D3924
	public GClass2380.IntersectionType GetSphereIntersection(ref Vector3 center, float radius, float frustumPadding = 0f)
	{
		bool flag = false;
		for (int i = 0; i < 6; i++)
		{
			Vector3 vector = this.Vector3_3[i];
			float num = this.Float_0[i];
			float num2 = vector.x * center.x + vector.y * center.y + vector.z * center.z + num;
			if (num2 < -radius - frustumPadding)
			{
				return GClass2380.IntersectionType.Disjoint;
			}
			flag |= (num2 <= radius);
		}
		if (!flag)
		{
			return GClass2380.IntersectionType.Contains;
		}
		return GClass2380.IntersectionType.Intersects;
	}

	// Token: 0x06009C64 RID: 40036 RVA: 0x004D57A0 File Offset: 0x004D39A0
	public GClass2380.IntersectionType GetSphereIntersection(ref BoundingSphere sphere, float frustumPadding = 0f)
	{
		bool flag = false;
		Vector3 position = sphere.position;
		float radius = sphere.radius;
		for (int i = 0; i < 6; i++)
		{
			Vector3 vector = this.Vector3_3[i];
			float num = this.Float_0[i];
			float num2 = vector.x * position.x + vector.y * position.y + vector.z * position.z + num;
			if (num2 < -radius - frustumPadding)
			{
				return GClass2380.IntersectionType.Disjoint;
			}
			flag |= (num2 <= radius);
		}
		if (!flag)
		{
			return GClass2380.IntersectionType.Contains;
		}
		return GClass2380.IntersectionType.Intersects;
	}

	// Token: 0x06009C65 RID: 40037 RVA: 0x004D5830 File Offset: 0x004D3A30
	public void CullSpheres(GClass2380.GStruct288[] spheres, int sphereCount)
	{
		Vector3 zero = Vector3.zero;
		Vector3 vector = this.Vector3_3[0];
		Vector3 vector2 = this.Vector3_3[1];
		Vector3 vector3 = this.Vector3_3[2];
		Vector3 vector4 = this.Vector3_3[3];
		Vector3 vector5 = this.Vector3_3[4];
		Vector3 vector6 = this.Vector3_3[5];
		float num = this.Float_0[0];
		float num2 = this.Float_0[1];
		float num3 = this.Float_0[2];
		float num4 = this.Float_0[3];
		float num5 = this.Float_0[4];
		float num6 = this.Float_0[5];
		for (int i = 0; i < sphereCount; i++)
		{
			GClass2380.GStruct288 gstruct = spheres[i];
			Vector3 sphereCenter = gstruct.SphereCenter;
			float sphereRadius = gstruct.SphereRadius;
			bool flag = vector.x * sphereCenter.x + vector.y * sphereCenter.y + vector.z * sphereCenter.z + num < -sphereRadius || vector2.x * sphereCenter.x + vector2.y * sphereCenter.y + vector2.z * sphereCenter.z + num2 < -sphereRadius || vector3.x * sphereCenter.x + vector3.y * sphereCenter.y + vector3.z * sphereCenter.z + num3 < -sphereRadius || vector4.x * sphereCenter.x + vector4.y * sphereCenter.y + vector4.z * sphereCenter.z + num4 < -sphereRadius || vector5.x * sphereCenter.x + vector5.y * sphereCenter.y + vector5.z * sphereCenter.z + num5 < -sphereRadius || vector6.x * sphereCenter.x + vector6.y * sphereCenter.y + vector6.z * sphereCenter.z + num6 < -sphereRadius;
			spheres[i].IsInFrustum = !flag;
		}
	}

	// Token: 0x06009C66 RID: 40038 RVA: 0x004D5A7C File Offset: 0x004D3C7C
	public bool IntersectsSphere(ref Vector3 center, float radius, float frustumPadding = 0f)
	{
		for (int i = 0; i < 6; i++)
		{
			Vector3 vector = this.Vector3_3[i];
			float num = this.Float_0[i];
			if (vector.x * center.x + vector.y * center.y + vector.z * center.z + num < -radius - frustumPadding)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06009C67 RID: 40039 RVA: 0x004D5AE0 File Offset: 0x004D3CE0
	public bool IntersectsSphere(ref BoundingSphere sphere, float frustumPadding = 0f)
	{
		Vector3 position = sphere.position;
		for (int i = 0; i < 6; i++)
		{
			Vector3 vector = this.Vector3_3[i];
			float num = this.Float_0[i];
			if (vector.x * position.x + vector.y * position.y + vector.z * position.z + num < -sphere.radius - frustumPadding)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06009C68 RID: 40040 RVA: 0x004D5B50 File Offset: 0x004D3D50
	public bool IntersectsBox(ref Bounds box, float frustumPadding = 0f)
	{
		if (box.Contains(this.Vector3_1[7]))
		{
			return true;
		}
		Vector3 center = box.center;
		Vector3 extents = box.extents;
		for (int i = 0; i < 6; i++)
		{
			Vector3 vector = this.Vector3_2[i];
			Vector3 vector2 = this.Vector3_3[i];
			float num = this.Float_0[i];
			float num2 = extents.x * vector.x + extents.y * vector.y + extents.z * vector.z;
			if (vector2.x * center.x + vector2.y * center.y + vector2.z * center.z + num2 < -num - frustumPadding)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06009C69 RID: 40041 RVA: 0x004D5C1C File Offset: 0x004D3E1C
	public GClass2380.IntersectionType GetBoxIntersection(ref Bounds box, float frustumPadding = 0f)
	{
		Vector3 center = box.center;
		Vector3 extents = box.extents;
		bool flag = false;
		for (int i = 0; i < 6; i++)
		{
			Vector3 vector = this.Vector3_2[i];
			Vector3 vector2 = this.Vector3_3[i];
			float num = this.Float_0[i];
			float num2 = extents.x * vector.x + extents.y * vector.y + extents.z * vector.z;
			float num3 = vector2.x * center.x + vector2.y * center.y + vector2.z * center.z;
			if (num3 + num2 < -num - frustumPadding)
			{
				return GClass2380.IntersectionType.Disjoint;
			}
			flag |= (num3 - num2 <= -num);
		}
		if (!flag)
		{
			return GClass2380.IntersectionType.Contains;
		}
		return GClass2380.IntersectionType.Intersects;
	}

	// Token: 0x06009C6A RID: 40042 RVA: 0x004D5CF4 File Offset: 0x004D3EF4
	public void CullBoxes(GClass2380.GStruct287[] boxes, int boxCount)
	{
		Vector3 vector = this.Vector3_2[0];
		Vector3 vector2 = this.Vector3_2[1];
		Vector3 vector3 = this.Vector3_2[2];
		Vector3 vector4 = this.Vector3_2[3];
		Vector3 vector5 = this.Vector3_2[4];
		Vector3 vector6 = this.Vector3_2[5];
		Vector3 vector7 = this.Vector3_3[0];
		Vector3 vector8 = this.Vector3_3[1];
		Vector3 vector9 = this.Vector3_3[2];
		Vector3 vector10 = this.Vector3_3[3];
		Vector3 vector11 = this.Vector3_3[4];
		Vector3 vector12 = this.Vector3_3[5];
		float num = this.Float_0[0];
		float num2 = this.Float_0[1];
		float num3 = this.Float_0[2];
		float num4 = this.Float_0[3];
		float num5 = this.Float_0[4];
		float num6 = this.Float_0[5];
		for (int i = 0; i < boxCount; i++)
		{
			GClass2380.GStruct287 gstruct = boxes[i];
			Vector3 boxCenter = gstruct.BoxCenter;
			Vector3 boxExtents = gstruct.BoxExtents;
			bool flag = boxExtents.x * vector.x + boxExtents.y * vector.y + boxExtents.z * vector.z + (vector7.x * boxCenter.x + vector7.y * boxCenter.y + vector7.z * boxCenter.z) < -num || boxExtents.x * vector2.x + boxExtents.y * vector2.y + boxExtents.z * vector2.z + (vector8.x * boxCenter.x + vector8.y * boxCenter.y + vector8.z * boxCenter.z) < -num2 || boxExtents.x * vector3.x + boxExtents.y * vector3.y + boxExtents.z * vector3.z + (vector9.x * boxCenter.x + vector9.y * boxCenter.y + vector9.z * boxCenter.z) < -num3 || boxExtents.x * vector4.x + boxExtents.y * vector4.y + boxExtents.z * vector4.z + (vector10.x * boxCenter.x + vector10.y * boxCenter.y + vector10.z * boxCenter.z) < -num4 || boxExtents.x * vector5.x + boxExtents.y * vector5.y + boxExtents.z * vector5.z + (vector11.x * boxCenter.x + vector11.y * boxCenter.y + vector11.z * boxCenter.z) < -num5 || boxExtents.x * vector6.x + boxExtents.y * vector6.y + boxExtents.z * vector6.z + (vector12.x * boxCenter.x + vector12.y * boxCenter.y + vector12.z * boxCenter.z) < -num6;
			boxes[i].IsInFrustum = !flag;
		}
	}

	// Token: 0x06009C6B RID: 40043 RVA: 0x004D609C File Offset: 0x004D429C
	public bool IntersectsOrientedBox(ref Bounds box, ref Vector3 right, ref Vector3 up, ref Vector3 forward, float frustumPadding = 0f)
	{
		Vector3 center = box.center;
		Vector3 extents = box.extents;
		for (int i = 0; i < 6; i++)
		{
			Vector3 vector = this.Vector3_3[i];
			float num = this.Float_0[i];
			float num2 = extents.x * Mathf.Abs(Vector3.Dot(vector, right)) + extents.y * Mathf.Abs(Vector3.Dot(vector, up)) + extents.z * Mathf.Abs(Vector3.Dot(vector, forward));
			if (vector.x * center.x + vector.y * center.y + vector.z * center.z + num2 < -num - frustumPadding)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06009C6C RID: 40044 RVA: 0x004D6164 File Offset: 0x004D4364
	public GClass2380.IntersectionType GetOrientedBoxIntersection(ref Bounds box, ref Vector3 right, ref Vector3 up, ref Vector3 forward, float frustumPadding = 0f)
	{
		Vector3 center = box.center;
		Vector3 extents = box.extents;
		bool flag = false;
		for (int i = 0; i < 6; i++)
		{
			Vector3 vector = this.Vector3_3[i];
			float num = this.Float_0[i];
			float num2 = extents.x * Mathf.Abs(Vector3.Dot(vector, right)) + extents.y * Mathf.Abs(Vector3.Dot(vector, up)) + extents.z * Mathf.Abs(Vector3.Dot(vector, forward));
			float num3 = vector.x * center.x + vector.y * center.y + vector.z * center.z;
			if (num3 + num2 < -num - frustumPadding)
			{
				return GClass2380.IntersectionType.Disjoint;
			}
			flag |= (num3 - num2 <= -num);
		}
		if (!flag)
		{
			return GClass2380.IntersectionType.Contains;
		}
		return GClass2380.IntersectionType.Intersects;
	}

	// Token: 0x06009C6D RID: 40045 RVA: 0x004D6250 File Offset: 0x004D4450
	public void method_0(Camera camera)
	{
		Transform transform = camera.transform;
		Vector3 position = transform.position;
		Quaternion rotation = transform.rotation;
		float farClipPlane = camera.farClipPlane;
		float nearClipPlane = camera.nearClipPlane;
		Vector3 a = rotation * Vector3.forward;
		Vector3 b = rotation * Vector3.right * camera.orthographicSize * camera.aspect;
		Vector3 b2 = rotation * Vector3.up * camera.orthographicSize;
		this.Vector3_1[0] = position + a * farClipPlane - b2 - b;
		this.Vector3_1[1] = position + a * farClipPlane + b2 - b;
		this.Vector3_1[2] = position + a * farClipPlane + b2 + b;
		this.Vector3_1[3] = position + a * farClipPlane - b2 + b;
		this.Vector3_1[4] = position + a * nearClipPlane - b2 - b;
		this.Vector3_1[5] = position + a * nearClipPlane + b2 - b;
		this.Vector3_1[6] = position + a * nearClipPlane + b2 + b;
		this.Vector3_1[7] = position + a * nearClipPlane - b2 + b;
	}

	// Token: 0x06009C6E RID: 40046 RVA: 0x004D63FC File Offset: 0x004D45FC
	public void method_1(Vector3 position, Quaternion orientation, float farClipPlane, float nearClipPlane, float orthographicSize, float aspect)
	{
		Vector3 a = orientation * Vector3.forward;
		Vector3 b = orientation * Vector3.right * orthographicSize * aspect;
		Vector3 b2 = orientation * Vector3.up * orthographicSize;
		this.Vector3_1[0] = position + a * farClipPlane - b2 - b;
		this.Vector3_1[1] = position + a * farClipPlane + b2 - b;
		this.Vector3_1[2] = position + a * farClipPlane + b2 + b;
		this.Vector3_1[3] = position + a * farClipPlane - b2 + b;
		this.Vector3_1[4] = position + a * nearClipPlane - b2 - b;
		this.Vector3_1[5] = position + a * nearClipPlane + b2 - b;
		this.Vector3_1[6] = position + a * nearClipPlane + b2 + b;
		this.Vector3_1[7] = position + a * nearClipPlane - b2 + b;
	}

	// Token: 0x06009C6F RID: 40047 RVA: 0x004D6570 File Offset: 0x004D4770
	public float GetNearHeight()
	{
		Vector3 b = this.Vector3_1[4];
		Vector3 vector = this.Vector3_1[5] - b;
		if (Vector3.Dot(vector, vector) > 1E-45f)
		{
			return vector.magnitude;
		}
		return 0f;
	}

	// Token: 0x06009C70 RID: 40048 RVA: 0x004D65B8 File Offset: 0x004D47B8
	public void method_2(ref Vector3 position, ref Quaternion orientation, float fov, float nearClipPlane, float farClipPlane, float aspect)
	{
		float num = fov * 0.5f;
		Vector3 b = Vector3.right * Mathf.Tan(num * 0.017453292f) * aspect;
		Vector3 b2 = Vector3.up * Mathf.Tan(num * 0.017453292f);
		Vector3 forward = Vector3.forward;
		Vector3 vector = forward - b + b2;
		float d = vector.magnitude * farClipPlane;
		vector.Normalize();
		vector *= d;
		Vector3 vector2 = forward + b + b2;
		vector2.Normalize();
		vector2 *= d;
		Vector3 vector3 = forward + b - b2;
		vector3.Normalize();
		vector3 *= d;
		Vector3 vector4 = forward - b - b2;
		vector4.Normalize();
		vector4 *= d;
		this.Vector3_1[0] = position + orientation * vector4;
		this.Vector3_1[1] = position + orientation * vector;
		this.Vector3_1[2] = position + orientation * vector2;
		this.Vector3_1[3] = position + orientation * vector3;
		vector = forward - b + b2;
		d = vector.magnitude * nearClipPlane;
		vector.Normalize();
		vector *= d;
		vector2 = forward + b + b2;
		vector2.Normalize();
		vector2 *= d;
		vector3 = forward + b - b2;
		vector3.Normalize();
		vector3 *= d;
		vector4 = forward - b - b2;
		vector4.Normalize();
		vector4 *= d;
		this.Vector3_1[4] = position + orientation * vector4;
		this.Vector3_1[5] = position + orientation * vector;
		this.Vector3_1[6] = position + orientation * vector2;
		this.Vector3_1[7] = position + orientation * vector3;
	}

	// Token: 0x04007ED9 RID: 32473
	public const int PlaneCount = 6;

	// Token: 0x04007EDA RID: 32474
	public const int CornerCount = 8;

	// Token: 0x04007EDB RID: 32475
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04007EDC RID: 32476
	[NonSerialized]
	public Vector3[] Vector3_1 = new Vector3[8];

	// Token: 0x04007EDD RID: 32477
	[NonSerialized]
	public Plane[] Plane_0 = new Plane[6];

	// Token: 0x04007EDE RID: 32478
	[NonSerialized]
	public Vector3[] Vector3_2 = new Vector3[6];

	// Token: 0x04007EDF RID: 32479
	[NonSerialized]
	public Vector3[] Vector3_3 = new Vector3[6];

	// Token: 0x04007EE0 RID: 32480
	[NonSerialized]
	public float[] Float_0 = new float[6];

	// Token: 0x02002CB4 RID: 11444
	public enum IntersectionType
	{
		// Token: 0x0400FB46 RID: 64326
		Disjoint,
		// Token: 0x0400FB47 RID: 64327
		Intersects,
		// Token: 0x0400FB48 RID: 64328
		Contains
	}

	// Token: 0x02002CB5 RID: 11445
	public struct GStruct287
	{
		// Token: 0x0400FB49 RID: 64329
		public Vector3 BoxCenter;

		// Token: 0x0400FB4A RID: 64330
		public Vector3 BoxExtents;

		// Token: 0x0400FB4B RID: 64331
		public bool IsInFrustum;
	}

	// Token: 0x02002CB6 RID: 11446
	public struct GStruct288
	{
		// Token: 0x0400FB4C RID: 64332
		public Vector3 SphereCenter;

		// Token: 0x0400FB4D RID: 64333
		public float SphereRadius;

		// Token: 0x0400FB4E RID: 64334
		public bool IsInFrustum;
	}
}
