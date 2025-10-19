using System;
using System.Reflection;
using UnityEngine;

// Token: 0x02000686 RID: 1670
public abstract class GClass810
{
	// Token: 0x06003764 RID: 14180 RVA: 0x00348BFC File Offset: 0x00346DFC
	public static void DebugPoint(Vector3 position, Color color, float scale = 1f, float duration = 0f, bool depthTest = true)
	{
		color = ((color == default(Color)) ? Color.white : color);
		Debug.DrawRay(position + Vector3.up * (scale * 0.5f), -Vector3.up * scale, color, duration, depthTest);
		Debug.DrawRay(position + Vector3.right * (scale * 0.5f), -Vector3.right * scale, color, duration, depthTest);
		Debug.DrawRay(position + Vector3.forward * (scale * 0.5f), -Vector3.forward * scale, color, duration, depthTest);
	}

	// Token: 0x06003765 RID: 14181 RVA: 0x0019B960 File Offset: 0x00199B60
	public static void DebugPoint(Vector3 position, float scale = 1f, float duration = 0f, bool depthTest = true, Color color = default(Color))
	{
		GClass810.DebugPoint(position, color, scale, duration, depthTest);
	}

	// Token: 0x06003766 RID: 14182 RVA: 0x00348CB8 File Offset: 0x00346EB8
	public static void DebugBounds(Bounds bounds, Color color, float duration = 0f, bool depthTest = true)
	{
		Vector3 center = bounds.center;
		float x = bounds.extents.x;
		float y = bounds.extents.y;
		float z = bounds.extents.z;
		Vector3 start = center + new Vector3(x, y, z);
		Vector3 vector = center + new Vector3(x, y, -z);
		Vector3 vector2 = center + new Vector3(-x, y, z);
		Vector3 vector3 = center + new Vector3(-x, y, -z);
		Vector3 vector4 = center + new Vector3(x, -y, z);
		Vector3 end = center + new Vector3(x, -y, -z);
		Vector3 vector5 = center + new Vector3(-x, -y, z);
		Vector3 vector6 = center + new Vector3(-x, -y, -z);
		Debug.DrawLine(start, vector2, color, duration, depthTest);
		Debug.DrawLine(start, vector, color, duration, depthTest);
		Debug.DrawLine(vector2, vector3, color, duration, depthTest);
		Debug.DrawLine(vector, vector3, color, duration, depthTest);
		Debug.DrawLine(start, vector4, color, duration, depthTest);
		Debug.DrawLine(vector, end, color, duration, depthTest);
		Debug.DrawLine(vector2, vector5, color, duration, depthTest);
		Debug.DrawLine(vector3, vector6, color, duration, depthTest);
		Debug.DrawLine(vector4, vector5, color, duration, depthTest);
		Debug.DrawLine(vector4, end, color, duration, depthTest);
		Debug.DrawLine(vector5, vector6, color, duration, depthTest);
		Debug.DrawLine(vector6, end, color, duration, depthTest);
	}

	// Token: 0x06003767 RID: 14183 RVA: 0x0019B96D File Offset: 0x00199B6D
	public static void DebugBounds(Bounds bounds, float duration = 0f, bool depthTest = true)
	{
		GClass810.DebugBounds(bounds, Color.white, duration, depthTest);
	}

	// Token: 0x06003768 RID: 14184 RVA: 0x00348E0C File Offset: 0x0034700C
	public static void DebugLocalCube(Transform transform, Vector3 size, Color color, Vector3 center = default(Vector3), float duration = 0f, bool depthTest = true)
	{
		Vector3 vector = transform.TransformPoint(center + -size * 0.5f);
		Vector3 vector2 = transform.TransformPoint(center + new Vector3(size.x, -size.y, -size.z) * 0.5f);
		Vector3 vector3 = transform.TransformPoint(center + new Vector3(size.x, -size.y, size.z) * 0.5f);
		Vector3 vector4 = transform.TransformPoint(center + new Vector3(-size.x, -size.y, size.z) * 0.5f);
		Vector3 vector5 = transform.TransformPoint(center + new Vector3(-size.x, size.y, -size.z) * 0.5f);
		Vector3 vector6 = transform.TransformPoint(center + new Vector3(size.x, size.y, -size.z) * 0.5f);
		Vector3 vector7 = transform.TransformPoint(center + size * 0.5f);
		Vector3 vector8 = transform.TransformPoint(center + new Vector3(-size.x, size.y, size.z) * 0.5f);
		Debug.DrawLine(vector, vector2, color, duration, depthTest);
		Debug.DrawLine(vector2, vector3, color, duration, depthTest);
		Debug.DrawLine(vector3, vector4, color, duration, depthTest);
		Debug.DrawLine(vector4, vector, color, duration, depthTest);
		Debug.DrawLine(vector5, vector6, color, duration, depthTest);
		Debug.DrawLine(vector6, vector7, color, duration, depthTest);
		Debug.DrawLine(vector7, vector8, color, duration, depthTest);
		Debug.DrawLine(vector8, vector5, color, duration, depthTest);
		Debug.DrawLine(vector, vector5, color, duration, depthTest);
		Debug.DrawLine(vector2, vector6, color, duration, depthTest);
		Debug.DrawLine(vector3, vector7, color, duration, depthTest);
		Debug.DrawLine(vector4, vector8, color, duration, depthTest);
	}

	// Token: 0x06003769 RID: 14185 RVA: 0x0034900C File Offset: 0x0034720C
	public static void DebugCube(Vector3 pos, Quaternion rot, Vector3 scale, Color c, float duration = 0f)
	{
		Matrix4x4 matrix4x = default(Matrix4x4);
		matrix4x.SetTRS(pos, rot, scale);
		Vector3 vector = matrix4x.MultiplyPoint(new Vector3(-0.5f, -0.5f, 0.5f));
		Vector3 vector2 = matrix4x.MultiplyPoint(new Vector3(0.5f, -0.5f, 0.5f));
		Vector3 vector3 = matrix4x.MultiplyPoint(new Vector3(0.5f, -0.5f, -0.5f));
		Vector3 vector4 = matrix4x.MultiplyPoint(new Vector3(-0.5f, -0.5f, -0.5f));
		Vector3 vector5 = matrix4x.MultiplyPoint(new Vector3(-0.5f, 0.5f, 0.5f));
		Vector3 vector6 = matrix4x.MultiplyPoint(new Vector3(0.5f, 0.5f, 0.5f));
		Vector3 vector7 = matrix4x.MultiplyPoint(new Vector3(0.5f, 0.5f, -0.5f));
		Vector3 vector8 = matrix4x.MultiplyPoint(new Vector3(-0.5f, 0.5f, -0.5f));
		Debug.DrawLine(vector, vector2, c, duration);
		Debug.DrawLine(vector2, vector3, c, duration);
		Debug.DrawLine(vector3, vector4, c, duration);
		Debug.DrawLine(vector4, vector, c, duration);
		Debug.DrawLine(vector5, vector6, c, duration);
		Debug.DrawLine(vector6, vector7, c, duration);
		Debug.DrawLine(vector7, vector8, c, duration);
		Debug.DrawLine(vector8, vector5, c, duration);
		Debug.DrawLine(vector, vector5, c, duration);
		Debug.DrawLine(vector2, vector6, c, duration);
		Debug.DrawLine(vector3, vector7, c, duration);
		Debug.DrawLine(vector4, vector8, c, duration);
	}

	// Token: 0x0600376A RID: 14186 RVA: 0x0019B97C File Offset: 0x00199B7C
	public static void DebugLocalCube(Transform transform, Vector3 size, Vector3 center = default(Vector3), float duration = 0f, bool depthTest = true)
	{
		GClass810.DebugLocalCube(transform, size, Color.white, center, duration, depthTest);
	}

	// Token: 0x0600376B RID: 14187 RVA: 0x00349198 File Offset: 0x00347398
	public static void DebugLocalCube(Matrix4x4 space, Vector3 size, Color color, Vector3 center = default(Vector3), float duration = 0f, bool depthTest = true)
	{
		color = ((color == default(Color)) ? Color.white : color);
		Vector3 vector = space.MultiplyPoint3x4(center + -size * 0.5f);
		Vector3 vector2 = space.MultiplyPoint3x4(center + new Vector3(size.x, -size.y, -size.z) * 0.5f);
		Vector3 vector3 = space.MultiplyPoint3x4(center + new Vector3(size.x, -size.y, size.z) * 0.5f);
		Vector3 vector4 = space.MultiplyPoint3x4(center + new Vector3(-size.x, -size.y, size.z) * 0.5f);
		Vector3 vector5 = space.MultiplyPoint3x4(center + new Vector3(-size.x, size.y, -size.z) * 0.5f);
		Vector3 vector6 = space.MultiplyPoint3x4(center + new Vector3(size.x, size.y, -size.z) * 0.5f);
		Vector3 vector7 = space.MultiplyPoint3x4(center + size * 0.5f);
		Vector3 vector8 = space.MultiplyPoint3x4(center + new Vector3(-size.x, size.y, size.z) * 0.5f);
		Debug.DrawLine(vector, vector2, color, duration, depthTest);
		Debug.DrawLine(vector2, vector3, color, duration, depthTest);
		Debug.DrawLine(vector3, vector4, color, duration, depthTest);
		Debug.DrawLine(vector4, vector, color, duration, depthTest);
		Debug.DrawLine(vector5, vector6, color, duration, depthTest);
		Debug.DrawLine(vector6, vector7, color, duration, depthTest);
		Debug.DrawLine(vector7, vector8, color, duration, depthTest);
		Debug.DrawLine(vector8, vector5, color, duration, depthTest);
		Debug.DrawLine(vector, vector5, color, duration, depthTest);
		Debug.DrawLine(vector2, vector6, color, duration, depthTest);
		Debug.DrawLine(vector3, vector7, color, duration, depthTest);
		Debug.DrawLine(vector4, vector8, color, duration, depthTest);
	}

	// Token: 0x0600376C RID: 14188 RVA: 0x0019B98E File Offset: 0x00199B8E
	public static void DebugLocalCube(Matrix4x4 space, Vector3 size, Vector3 center = default(Vector3), float duration = 0f, bool depthTest = true)
	{
		GClass810.DebugLocalCube(space, size, Color.white, center, duration, depthTest);
	}

	// Token: 0x0600376D RID: 14189 RVA: 0x003493C0 File Offset: 0x003475C0
	public static void DebugCircle(Vector3 position, Vector3 up, Color color, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		Vector3 vector = up.normalized * radius;
		Vector3 vector2 = Vector3.Slerp(vector, -vector, 0.5f);
		Vector3 vector3 = Vector3.Cross(vector, vector2).normalized * radius;
		Matrix4x4 matrix4x = default(Matrix4x4);
		matrix4x[0] = vector3.x;
		matrix4x[1] = vector3.y;
		matrix4x[2] = vector3.z;
		matrix4x[4] = vector.x;
		matrix4x[5] = vector.y;
		matrix4x[6] = vector.z;
		matrix4x[8] = vector2.x;
		matrix4x[9] = vector2.y;
		matrix4x[10] = vector2.z;
		Vector3 start = position + matrix4x.MultiplyPoint3x4(new Vector3(Mathf.Cos(0f), 0f, Mathf.Sin(0f)));
		Vector3 vector4 = Vector3.zero;
		color = ((color == default(Color)) ? Color.white : color);
		for (int i = 0; i < 91; i++)
		{
			vector4.x = Mathf.Cos((float)(i * 4) * 0.017453292f);
			vector4.z = Mathf.Sin((float)(i * 4) * 0.017453292f);
			vector4.y = 0f;
			vector4 = position + matrix4x.MultiplyPoint3x4(vector4);
			Debug.DrawLine(start, vector4, color, duration, depthTest);
			start = vector4;
		}
	}

	// Token: 0x0600376E RID: 14190 RVA: 0x0019B9A0 File Offset: 0x00199BA0
	public static void DebugCircle(Vector3 position, Color color, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		GClass810.DebugCircle(position, Vector3.up, color, radius, duration, depthTest);
	}

	// Token: 0x0600376F RID: 14191 RVA: 0x0019B9B2 File Offset: 0x00199BB2
	public static void DebugCircle(Vector3 position, Vector3 up, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		GClass810.DebugCircle(position, up, Color.white, radius, duration, depthTest);
	}

	// Token: 0x06003770 RID: 14192 RVA: 0x0019B9C4 File Offset: 0x00199BC4
	public static void DebugCircle(Vector3 position, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		GClass810.DebugCircle(position, Vector3.up, Color.white, radius, duration, depthTest);
	}

	// Token: 0x06003771 RID: 14193 RVA: 0x0034954C File Offset: 0x0034774C
	public static void DebugWireSphere(Vector3 position, Color color, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		float num = 10f;
		Vector3 start = new Vector3(position.x, position.y + radius * Mathf.Sin(0f), position.z + radius * Mathf.Cos(0f));
		Vector3 start2 = new Vector3(position.x + radius * Mathf.Cos(0f), position.y, position.z + radius * Mathf.Sin(0f));
		Vector3 start3 = new Vector3(position.x + radius * Mathf.Cos(0f), position.y + radius * Mathf.Sin(0f), position.z);
		for (int i = 1; i < 37; i++)
		{
			Vector3 vector = new Vector3(position.x, position.y + radius * Mathf.Sin(num * (float)i * 0.017453292f), position.z + radius * Mathf.Cos(num * (float)i * 0.017453292f));
			Vector3 vector2 = new Vector3(position.x + radius * Mathf.Cos(num * (float)i * 0.017453292f), position.y, position.z + radius * Mathf.Sin(num * (float)i * 0.017453292f));
			Vector3 vector3 = new Vector3(position.x + radius * Mathf.Cos(num * (float)i * 0.017453292f), position.y + radius * Mathf.Sin(num * (float)i * 0.017453292f), position.z);
			Debug.DrawLine(start, vector, color, duration, depthTest);
			Debug.DrawLine(start2, vector2, color, duration, depthTest);
			Debug.DrawLine(start3, vector3, color, duration, depthTest);
			start = vector;
			start2 = vector2;
			start3 = vector3;
		}
	}

	// Token: 0x06003772 RID: 14194 RVA: 0x0019B9D9 File Offset: 0x00199BD9
	public static void DebugWireSphere(Vector3 position, float radius = 1f, Color? color = null, float duration = 0f, bool depthTest = true)
	{
		if (color == null)
		{
			color = new Color?(Color.white);
		}
		GClass810.DebugWireSphere(position, color.Value, radius, duration, depthTest);
	}

	// Token: 0x06003773 RID: 14195 RVA: 0x003496FC File Offset: 0x003478FC
	public static void DebugCylinder(Vector3 start, Vector3 end, Color color, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		Vector3 vector = (end - start).normalized * radius;
		Vector3 vector2 = Vector3.Slerp(vector, -vector, 0.5f);
		Vector3 b = Vector3.Cross(vector, vector2).normalized * radius;
		GClass810.DebugCircle(start, vector, color, radius, duration, depthTest);
		GClass810.DebugCircle(end, -vector, color, radius, duration, depthTest);
		GClass810.DebugCircle((start + end) * 0.5f, vector, color, radius, duration, depthTest);
		Debug.DrawLine(start + b, end + b, color, duration, depthTest);
		Debug.DrawLine(start - b, end - b, color, duration, depthTest);
		Debug.DrawLine(start + vector2, end + vector2, color, duration, depthTest);
		Debug.DrawLine(start - vector2, end - vector2, color, duration, depthTest);
		Debug.DrawLine(start - b, start + b, color, duration, depthTest);
		Debug.DrawLine(start - vector2, start + vector2, color, duration, depthTest);
		Debug.DrawLine(end - b, end + b, color, duration, depthTest);
		Debug.DrawLine(end - vector2, end + vector2, color, duration, depthTest);
	}

	// Token: 0x06003774 RID: 14196 RVA: 0x0019BA01 File Offset: 0x00199C01
	public static void DebugCylinder(Vector3 start, Vector3 end, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		GClass810.DebugCylinder(start, end, Color.white, radius, duration, depthTest);
	}

	// Token: 0x06003775 RID: 14197 RVA: 0x00349844 File Offset: 0x00347A44
	public static void DebugCone(Vector3 position, Vector3 direction, Color color, float angle = 45f, float duration = 0f, bool depthTest = true)
	{
		float magnitude = direction.magnitude;
		Vector3 vector = direction;
		Vector3 vector2 = Vector3.Slerp(vector, -vector, 0.5f);
		Vector3 vector3 = Vector3.Cross(vector, vector2).normalized * magnitude;
		direction = direction.normalized;
		Vector3 direction2 = Vector3.Slerp(vector, vector2, angle / 90f);
		Plane plane = new Plane(-direction, position + vector);
		Ray ray = new Ray(position, direction2);
		float num;
		plane.Raycast(ray, out num);
		Debug.DrawRay(position, direction2.normalized * num, color);
		Debug.DrawRay(position, Vector3.Slerp(vector, -vector2, angle / 90f).normalized * num, color, duration, depthTest);
		Debug.DrawRay(position, Vector3.Slerp(vector, vector3, angle / 90f).normalized * num, color, duration, depthTest);
		Debug.DrawRay(position, Vector3.Slerp(vector, -vector3, angle / 90f).normalized * num, color, duration, depthTest);
		GClass810.DebugCircle(position + vector, direction, color, (vector - direction2.normalized * num).magnitude, duration, depthTest);
		GClass810.DebugCircle(position + vector * 0.5f, direction, color, (vector * 0.5f - direction2.normalized * (num * 0.5f)).magnitude, duration, depthTest);
	}

	// Token: 0x06003776 RID: 14198 RVA: 0x0019BA13 File Offset: 0x00199C13
	public static void DebugCone(Vector3 position, Vector3 direction, float angle = 45f, float duration = 0f, bool depthTest = true)
	{
		GClass810.DebugCone(position, direction, Color.white, angle, duration, depthTest);
	}

	// Token: 0x06003777 RID: 14199 RVA: 0x0019BA25 File Offset: 0x00199C25
	public static void DebugCone(Vector3 position, Color color, float angle = 45f, float duration = 0f, bool depthTest = true)
	{
		GClass810.DebugCone(position, Vector3.up, color, angle, duration, depthTest);
	}

	// Token: 0x06003778 RID: 14200 RVA: 0x0019BA37 File Offset: 0x00199C37
	public static void DebugCone(Vector3 position, float angle = 45f, float duration = 0f, bool depthTest = true)
	{
		GClass810.DebugCone(position, Vector3.up, Color.white, angle, duration, depthTest);
	}

	// Token: 0x06003779 RID: 14201 RVA: 0x0019BA4C File Offset: 0x00199C4C
	public static void DebugArrow(Vector3 position, Vector3 direction, Color color, float duration = 0f, bool depthTest = true)
	{
		Debug.DrawRay(position, direction, color, duration, depthTest);
		GClass810.DebugCone(position + direction, -direction * 0.333f, color, 15f, duration, depthTest);
	}

	// Token: 0x0600377A RID: 14202 RVA: 0x0019BA7E File Offset: 0x00199C7E
	public static void DebugArrow(Vector3 position, Vector3 direction, float duration = 0f, bool depthTest = true)
	{
		GClass810.DebugArrow(position, direction, Color.white, duration, depthTest);
	}

	// Token: 0x0600377B RID: 14203 RVA: 0x003499DC File Offset: 0x00347BDC
	public static void DebugCapsule(Vector3 start, Vector3 end, Color color, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		Vector3 vector = (end - start).normalized * radius;
		Vector3 vector2 = Vector3.Slerp(vector, -vector, 0.5f);
		Vector3 vector3 = Vector3.Cross(vector, vector2).normalized * radius;
		float magnitude = (start - end).magnitude;
		float d = Mathf.Max(0f, magnitude * 0.5f - radius);
		Vector3 vector4 = (end + start) * 0.5f;
		start = vector4 + (start - vector4).normalized * d;
		end = vector4 + (end - vector4).normalized * d;
		GClass810.DebugCircle(start, vector, color, radius, duration, depthTest);
		GClass810.DebugCircle(end, -vector, color, radius, duration, depthTest);
		Debug.DrawLine(start + vector3, end + vector3, color, duration, depthTest);
		Debug.DrawLine(start - vector3, end - vector3, color, duration, depthTest);
		Debug.DrawLine(start + vector2, end + vector2, color, duration, depthTest);
		Debug.DrawLine(start - vector2, end - vector2, color, duration, depthTest);
		for (int i = 1; i < 26; i++)
		{
			Debug.DrawLine(Vector3.Slerp(vector3, -vector, (float)i / 25f) + start, Vector3.Slerp(vector3, -vector, (float)(i - 1) / 25f) + start, color, duration, depthTest);
			Debug.DrawLine(Vector3.Slerp(-vector3, -vector, (float)i / 25f) + start, Vector3.Slerp(-vector3, -vector, (float)(i - 1) / 25f) + start, color, duration, depthTest);
			Debug.DrawLine(Vector3.Slerp(vector2, -vector, (float)i / 25f) + start, Vector3.Slerp(vector2, -vector, (float)(i - 1) / 25f) + start, color, duration, depthTest);
			Debug.DrawLine(Vector3.Slerp(-vector2, -vector, (float)i / 25f) + start, Vector3.Slerp(-vector2, -vector, (float)(i - 1) / 25f) + start, color, duration, depthTest);
			Debug.DrawLine(Vector3.Slerp(vector3, vector, (float)i / 25f) + end, Vector3.Slerp(vector3, vector, (float)(i - 1) / 25f) + end, color, duration, depthTest);
			Debug.DrawLine(Vector3.Slerp(-vector3, vector, (float)i / 25f) + end, Vector3.Slerp(-vector3, vector, (float)(i - 1) / 25f) + end, color, duration, depthTest);
			Debug.DrawLine(Vector3.Slerp(vector2, vector, (float)i / 25f) + end, Vector3.Slerp(vector2, vector, (float)(i - 1) / 25f) + end, color, duration, depthTest);
			Debug.DrawLine(Vector3.Slerp(-vector2, vector, (float)i / 25f) + end, Vector3.Slerp(-vector2, vector, (float)(i - 1) / 25f) + end, color, duration, depthTest);
		}
	}

	// Token: 0x0600377C RID: 14204 RVA: 0x0019BA8E File Offset: 0x00199C8E
	public static void DebugCapsule(Vector3 start, Vector3 end, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		GClass810.DebugCapsule(start, end, Color.white, radius, duration, depthTest);
	}

	// Token: 0x0600377D RID: 14205 RVA: 0x00349D50 File Offset: 0x00347F50
	public static void DrawPoint(Vector3 position, Color color, float scale = 1f)
	{
		Color color2 = Gizmos.color;
		Gizmos.color = color;
		Gizmos.DrawRay(position + Vector3.up * (scale * 0.5f), -Vector3.up * scale);
		Gizmos.DrawRay(position + Vector3.right * (scale * 0.5f), -Vector3.right * scale);
		Gizmos.DrawRay(position + Vector3.forward * (scale * 0.5f), -Vector3.forward * scale);
		Gizmos.color = color2;
	}

	// Token: 0x0600377E RID: 14206 RVA: 0x0019BAA0 File Offset: 0x00199CA0
	public static void DrawPoint(Vector3 position, float scale = 1f)
	{
		GClass810.DrawPoint(position, Color.white, scale);
	}

	// Token: 0x0600377F RID: 14207 RVA: 0x00349DF4 File Offset: 0x00347FF4
	public static void DrawBounds(Bounds bounds, Color color)
	{
		Vector3 center = bounds.center;
		float x = bounds.extents.x;
		float y = bounds.extents.y;
		float z = bounds.extents.z;
		Vector3 from = center + new Vector3(x, y, z);
		Vector3 vector = center + new Vector3(x, y, -z);
		Vector3 vector2 = center + new Vector3(-x, y, z);
		Vector3 vector3 = center + new Vector3(-x, y, -z);
		Vector3 vector4 = center + new Vector3(x, -y, z);
		Vector3 to = center + new Vector3(x, -y, -z);
		Vector3 vector5 = center + new Vector3(-x, -y, z);
		Vector3 vector6 = center + new Vector3(-x, -y, -z);
		Color color2 = Gizmos.color;
		Gizmos.color = color;
		Gizmos.DrawLine(from, vector2);
		Gizmos.DrawLine(from, vector);
		Gizmos.DrawLine(vector2, vector3);
		Gizmos.DrawLine(vector, vector3);
		Gizmos.DrawLine(from, vector4);
		Gizmos.DrawLine(vector, to);
		Gizmos.DrawLine(vector2, vector5);
		Gizmos.DrawLine(vector3, vector6);
		Gizmos.DrawLine(vector4, vector5);
		Gizmos.DrawLine(vector4, to);
		Gizmos.DrawLine(vector5, vector6);
		Gizmos.DrawLine(vector6, to);
		Gizmos.color = color2;
	}

	// Token: 0x06003780 RID: 14208 RVA: 0x0019BAAE File Offset: 0x00199CAE
	public static void DrawBounds(Bounds bounds)
	{
		GClass810.DrawBounds(bounds, Color.white);
	}

	// Token: 0x06003781 RID: 14209 RVA: 0x00349F34 File Offset: 0x00348134
	public static void DrawLocalCube(Transform transform, Vector3 size, Color color, Vector3 center = default(Vector3))
	{
		Color color2 = Gizmos.color;
		Gizmos.color = color;
		Vector3 vector = transform.TransformPoint(center + -size * 0.5f);
		Vector3 vector2 = transform.TransformPoint(center + new Vector3(size.x, -size.y, -size.z) * 0.5f);
		Vector3 vector3 = transform.TransformPoint(center + new Vector3(size.x, -size.y, size.z) * 0.5f);
		Vector3 vector4 = transform.TransformPoint(center + new Vector3(-size.x, -size.y, size.z) * 0.5f);
		Vector3 vector5 = transform.TransformPoint(center + new Vector3(-size.x, size.y, -size.z) * 0.5f);
		Vector3 vector6 = transform.TransformPoint(center + new Vector3(size.x, size.y, -size.z) * 0.5f);
		Vector3 vector7 = transform.TransformPoint(center + size * 0.5f);
		Vector3 vector8 = transform.TransformPoint(center + new Vector3(-size.x, size.y, size.z) * 0.5f);
		Gizmos.DrawLine(vector, vector2);
		Gizmos.DrawLine(vector2, vector3);
		Gizmos.DrawLine(vector3, vector4);
		Gizmos.DrawLine(vector4, vector);
		Gizmos.DrawLine(vector5, vector6);
		Gizmos.DrawLine(vector6, vector7);
		Gizmos.DrawLine(vector7, vector8);
		Gizmos.DrawLine(vector8, vector5);
		Gizmos.DrawLine(vector, vector5);
		Gizmos.DrawLine(vector2, vector6);
		Gizmos.DrawLine(vector3, vector7);
		Gizmos.DrawLine(vector4, vector8);
		Gizmos.color = color2;
	}

	// Token: 0x06003782 RID: 14210 RVA: 0x0019BABB File Offset: 0x00199CBB
	public static void DrawLocalCube(Transform transform, Vector3 size, Vector3 center = default(Vector3))
	{
		GClass810.DrawLocalCube(transform, size, Color.white, center);
	}

	// Token: 0x06003783 RID: 14211 RVA: 0x0034A108 File Offset: 0x00348308
	public static void DrawLocalCube(Matrix4x4 space, Vector3 size, Color color, Vector3 center = default(Vector3))
	{
		Color color2 = Gizmos.color;
		Gizmos.color = color;
		Vector3 vector = space.MultiplyPoint3x4(center + -size * 0.5f);
		Vector3 vector2 = space.MultiplyPoint3x4(center + new Vector3(size.x, -size.y, -size.z) * 0.5f);
		Vector3 vector3 = space.MultiplyPoint3x4(center + new Vector3(size.x, -size.y, size.z) * 0.5f);
		Vector3 vector4 = space.MultiplyPoint3x4(center + new Vector3(-size.x, -size.y, size.z) * 0.5f);
		Vector3 vector5 = space.MultiplyPoint3x4(center + new Vector3(-size.x, size.y, -size.z) * 0.5f);
		Vector3 vector6 = space.MultiplyPoint3x4(center + new Vector3(size.x, size.y, -size.z) * 0.5f);
		Vector3 vector7 = space.MultiplyPoint3x4(center + size * 0.5f);
		Vector3 vector8 = space.MultiplyPoint3x4(center + new Vector3(-size.x, size.y, size.z) * 0.5f);
		Gizmos.DrawLine(vector, vector2);
		Gizmos.DrawLine(vector2, vector3);
		Gizmos.DrawLine(vector3, vector4);
		Gizmos.DrawLine(vector4, vector);
		Gizmos.DrawLine(vector5, vector6);
		Gizmos.DrawLine(vector6, vector7);
		Gizmos.DrawLine(vector7, vector8);
		Gizmos.DrawLine(vector8, vector5);
		Gizmos.DrawLine(vector, vector5);
		Gizmos.DrawLine(vector2, vector6);
		Gizmos.DrawLine(vector3, vector7);
		Gizmos.DrawLine(vector4, vector8);
		Gizmos.color = color2;
	}

	// Token: 0x06003784 RID: 14212 RVA: 0x0019BACA File Offset: 0x00199CCA
	public static void DrawLocalCube(Matrix4x4 space, Vector3 size, Vector3 center = default(Vector3))
	{
		GClass810.DrawLocalCube(space, size, Color.white, center);
	}

	// Token: 0x06003785 RID: 14213 RVA: 0x0034A2E4 File Offset: 0x003484E4
	public static void DrawCircle(Vector3 position, Vector3 up, Color color, float radius = 1f)
	{
		up = ((up == Vector3.zero) ? Vector3.up : up).normalized * radius;
		Vector3 vector = Vector3.Slerp(up, -up, 0.5f);
		Vector3 vector2 = Vector3.Cross(up, vector).normalized * radius;
		Matrix4x4 matrix4x = default(Matrix4x4);
		matrix4x[0] = vector2.x;
		matrix4x[1] = vector2.y;
		matrix4x[2] = vector2.z;
		matrix4x[4] = up.x;
		matrix4x[5] = up.y;
		matrix4x[6] = up.z;
		matrix4x[8] = vector.x;
		matrix4x[9] = vector.y;
		matrix4x[10] = vector.z;
		Vector3 from = position + matrix4x.MultiplyPoint3x4(new Vector3(Mathf.Cos(0f), 0f, Mathf.Sin(0f)));
		Vector3 vector3 = Vector3.zero;
		Color color2 = Gizmos.color;
		Gizmos.color = ((color == default(Color)) ? Color.white : color);
		for (int i = 0; i < 91; i++)
		{
			vector3.x = Mathf.Cos((float)(i * 4) * 0.017453292f);
			vector3.z = Mathf.Sin((float)(i * 4) * 0.017453292f);
			vector3.y = 0f;
			vector3 = position + matrix4x.MultiplyPoint3x4(vector3);
			Gizmos.DrawLine(from, vector3);
			from = vector3;
		}
		Gizmos.color = color2;
	}

	// Token: 0x06003786 RID: 14214 RVA: 0x0019BAD9 File Offset: 0x00199CD9
	public static void DrawCircle(Vector3 position, Color color, float radius = 1f)
	{
		GClass810.DrawCircle(position, Vector3.up, color, radius);
	}

	// Token: 0x06003787 RID: 14215 RVA: 0x0019BAE8 File Offset: 0x00199CE8
	public static void DrawCircle(Vector3 position, Vector3 up, float radius = 1f)
	{
		GClass810.DrawCircle(position, position, Color.white, radius);
	}

	// Token: 0x06003788 RID: 14216 RVA: 0x0019BAF7 File Offset: 0x00199CF7
	public static void DrawCircle(Vector3 position, float radius = 1f)
	{
		GClass810.DrawCircle(position, Vector3.up, Color.white, radius);
	}

	// Token: 0x06003789 RID: 14217 RVA: 0x0034A494 File Offset: 0x00348694
	public static void DrawCylinder(Vector3 start, Vector3 end, Color color, float radius = 1f)
	{
		Vector3 vector = (end - start).normalized * radius;
		Vector3 vector2 = Vector3.Slerp(vector, -vector, 0.5f);
		Vector3 b = Vector3.Cross(vector, vector2).normalized * radius;
		GClass810.DrawCircle(start, vector, color, radius);
		GClass810.DrawCircle(end, -vector, color, radius);
		GClass810.DrawCircle((start + end) * 0.5f, vector, color, radius);
		Color color2 = Gizmos.color;
		Gizmos.color = color;
		Gizmos.DrawLine(start + b, end + b);
		Gizmos.DrawLine(start - b, end - b);
		Gizmos.DrawLine(start + vector2, end + vector2);
		Gizmos.DrawLine(start - vector2, end - vector2);
		Gizmos.DrawLine(start - b, start + b);
		Gizmos.DrawLine(start - vector2, start + vector2);
		Gizmos.DrawLine(end - b, end + b);
		Gizmos.DrawLine(end - vector2, end + vector2);
		Gizmos.color = color2;
	}

	// Token: 0x0600378A RID: 14218 RVA: 0x0019BB0A File Offset: 0x00199D0A
	public static void DrawCylinder(Vector3 start, Vector3 end, float radius = 1f)
	{
		GClass810.DrawCylinder(start, end, Color.white, radius);
	}

	// Token: 0x0600378B RID: 14219 RVA: 0x0034A5B8 File Offset: 0x003487B8
	public static void DrawCone(Vector3 position, Vector3 direction, Color color, float angle = 45f)
	{
		float magnitude = direction.magnitude;
		Vector3 vector = direction;
		Vector3 vector2 = Vector3.Slerp(vector, -vector, 0.5f);
		Vector3 vector3 = Vector3.Cross(vector, vector2).normalized * magnitude;
		direction = direction.normalized;
		Vector3 direction2 = Vector3.Slerp(vector, vector2, angle / 90f);
		Plane plane = new Plane(-direction, position + vector);
		Ray ray = new Ray(position, direction2);
		float num;
		plane.Raycast(ray, out num);
		Color color2 = Gizmos.color;
		Gizmos.color = color;
		Gizmos.DrawRay(position, direction2.normalized * num);
		Gizmos.DrawRay(position, Vector3.Slerp(vector, -vector2, angle / 90f).normalized * num);
		Gizmos.DrawRay(position, Vector3.Slerp(vector, vector3, angle / 90f).normalized * num);
		Gizmos.DrawRay(position, Vector3.Slerp(vector, -vector3, angle / 90f).normalized * num);
		GClass810.DrawCircle(position + vector, direction, color, (vector - direction2.normalized * num).magnitude);
		GClass810.DrawCircle(position + vector * 0.5f, direction, color, (vector * 0.5f - direction2.normalized * (num * 0.5f)).magnitude);
		Gizmos.color = color2;
	}

	// Token: 0x0600378C RID: 14220 RVA: 0x0019BB19 File Offset: 0x00199D19
	public static void DrawCone(Vector3 position, Vector3 direction, float angle = 45f)
	{
		GClass810.DrawCone(position, direction, Color.white, angle);
	}

	// Token: 0x0600378D RID: 14221 RVA: 0x0019BB28 File Offset: 0x00199D28
	public static void DrawCone(Vector3 position, Color color, float angle = 45f)
	{
		GClass810.DrawCone(position, Vector3.up, color, angle);
	}

	// Token: 0x0600378E RID: 14222 RVA: 0x0019BB37 File Offset: 0x00199D37
	public static void DrawCone(Vector3 position, float angle = 45f)
	{
		GClass810.DrawCone(position, Vector3.up, Color.white, angle);
	}

	// Token: 0x0600378F RID: 14223 RVA: 0x0019BB4A File Offset: 0x00199D4A
	public static void DrawArrow(Vector3 position, Vector3 direction, Color color)
	{
		Color color2 = Gizmos.color;
		Gizmos.color = color;
		Gizmos.DrawRay(position, direction);
		GClass810.DrawCone(position + direction, -direction * 0.333f, color, 15f);
		Gizmos.color = color2;
	}

	// Token: 0x06003790 RID: 14224 RVA: 0x0019BB85 File Offset: 0x00199D85
	public static void DrawArrow(Vector3 position, Vector3 direction)
	{
		GClass810.DrawArrow(position, direction, Color.white);
	}

	// Token: 0x06003791 RID: 14225 RVA: 0x0034A748 File Offset: 0x00348948
	public static void DrawCapsule(Vector3 start, Vector3 end, Color color, float radius = 1f)
	{
		Vector3 vector = (end - start).normalized * radius;
		Vector3 vector2 = Vector3.Slerp(vector, -vector, 0.5f);
		Vector3 vector3 = Vector3.Cross(vector, vector2).normalized * radius;
		Color color2 = Gizmos.color;
		Gizmos.color = color;
		float magnitude = (start - end).magnitude;
		float d = Mathf.Max(0f, magnitude * 0.5f - radius);
		Vector3 vector4 = (end + start) * 0.5f;
		start = vector4 + (start - vector4).normalized * d;
		end = vector4 + (end - vector4).normalized * d;
		GClass810.DrawCircle(start, vector, color, radius);
		GClass810.DrawCircle(end, -vector, color, radius);
		Gizmos.DrawLine(start + vector3, end + vector3);
		Gizmos.DrawLine(start - vector3, end - vector3);
		Gizmos.DrawLine(start + vector2, end + vector2);
		Gizmos.DrawLine(start - vector2, end - vector2);
		for (int i = 1; i < 26; i++)
		{
			Gizmos.DrawLine(Vector3.Slerp(vector3, -vector, (float)i / 25f) + start, Vector3.Slerp(vector3, -vector, (float)(i - 1) / 25f) + start);
			Gizmos.DrawLine(Vector3.Slerp(-vector3, -vector, (float)i / 25f) + start, Vector3.Slerp(-vector3, -vector, (float)(i - 1) / 25f) + start);
			Gizmos.DrawLine(Vector3.Slerp(vector2, -vector, (float)i / 25f) + start, Vector3.Slerp(vector2, -vector, (float)(i - 1) / 25f) + start);
			Gizmos.DrawLine(Vector3.Slerp(-vector2, -vector, (float)i / 25f) + start, Vector3.Slerp(-vector2, -vector, (float)(i - 1) / 25f) + start);
			Gizmos.DrawLine(Vector3.Slerp(vector3, vector, (float)i / 25f) + end, Vector3.Slerp(vector3, vector, (float)(i - 1) / 25f) + end);
			Gizmos.DrawLine(Vector3.Slerp(-vector3, vector, (float)i / 25f) + end, Vector3.Slerp(-vector3, vector, (float)(i - 1) / 25f) + end);
			Gizmos.DrawLine(Vector3.Slerp(vector2, vector, (float)i / 25f) + end, Vector3.Slerp(vector2, vector, (float)(i - 1) / 25f) + end);
			Gizmos.DrawLine(Vector3.Slerp(-vector2, vector, (float)i / 25f) + end, Vector3.Slerp(-vector2, vector, (float)(i - 1) / 25f) + end);
		}
		Gizmos.color = color2;
	}

	// Token: 0x06003792 RID: 14226 RVA: 0x0019BB93 File Offset: 0x00199D93
	public static void DrawCapsule(Vector3 start, Vector3 end, float radius = 1f)
	{
		GClass810.DrawCapsule(start, end, Color.white, radius);
	}

	// Token: 0x06003793 RID: 14227 RVA: 0x0034AA8C File Offset: 0x00348C8C
	public static void smethod_0(Plane plane, float r, Color color, bool debug)
	{
		Color color2 = Gizmos.color;
		if (!debug)
		{
			Gizmos.color = color;
		}
		float a = Vector3.Dot(plane.normal, Vector3.forward);
		Vector3 a2;
		if (!Mathf.Approximately(a, 1f) && !Mathf.Approximately(a, -1f))
		{
			a2 = Vector3.Cross(plane.normal, Vector3.forward);
		}
		else
		{
			a2 = Vector3.Cross(plane.normal, Vector3.up);
		}
		a2.Normalize();
		Vector3 vector = plane.normal * -plane.distance;
		Vector3 vector2 = vector + a2 * r;
		float angle = 90f;
		for (int i = 0; i < 4; i++)
		{
			Vector3 vector3 = Quaternion.AngleAxis(angle, plane.normal) * vector2;
			if (debug)
			{
				Debug.DrawLine(vector2, vector3, color);
			}
			else
			{
				Gizmos.DrawLine(vector2, vector3);
			}
			vector2 = vector3;
		}
		if (debug)
		{
			Debug.DrawLine(vector, vector + plane.normal * r, color);
		}
		else
		{
			Gizmos.DrawLine(vector, vector + plane.normal * r);
		}
		if (!debug)
		{
			Gizmos.color = color2;
		}
	}

	// Token: 0x06003794 RID: 14228 RVA: 0x0019BBA2 File Offset: 0x00199DA2
	public static void DrawPlane(Plane plane, float r, Color color)
	{
		GClass810.smethod_0(plane, r, color, false);
	}

	// Token: 0x06003795 RID: 14229 RVA: 0x0019BBAD File Offset: 0x00199DAD
	public static void DebugPlane(Plane plane, float r, Color color)
	{
		GClass810.smethod_0(plane, r, color, true);
	}

	// Token: 0x06003796 RID: 14230 RVA: 0x0034ABB0 File Offset: 0x00348DB0
	public static void DebugPlane(Vector3 position, Vector3 normal, Color color)
	{
		Vector3 vector;
		if (normal.normalized != Vector3.forward)
		{
			vector = Vector3.Cross(normal, Vector3.forward).normalized * normal.magnitude;
		}
		else
		{
			vector = Vector3.Cross(normal, Vector3.up).normalized * normal.magnitude;
		}
		Vector3 vector2 = position + vector;
		Vector3 vector3 = position - vector;
		vector = Quaternion.AngleAxis(90f, normal) * vector;
		Vector3 vector4 = position + vector;
		Vector3 vector5 = position - vector;
		Debug.DrawLine(vector2, vector3, color);
		Debug.DrawLine(vector4, vector5, color);
		Debug.DrawLine(vector2, vector4, color);
		Debug.DrawLine(vector4, vector3, color);
		Debug.DrawLine(vector3, vector5, color);
		Debug.DrawLine(vector5, vector2, color);
		Debug.DrawRay(position, normal, Color.red);
	}

	// Token: 0x06003797 RID: 14231 RVA: 0x0034AC88 File Offset: 0x00348E88
	public static string MethodsOfObject(object obj, bool includeInfo = false)
	{
		string text = "";
		MethodInfo[] methods = obj.GetType().GetMethods();
		for (int i = 0; i < methods.Length; i++)
		{
			if (includeInfo)
			{
				string str = text;
				MethodInfo methodInfo = methods[i];
				text = str + ((methodInfo != null) ? methodInfo.ToString() : null) + "\n";
			}
			else
			{
				text = text + methods[i].Name + "\n";
			}
		}
		return text;
	}

	// Token: 0x06003798 RID: 14232 RVA: 0x0034ACEC File Offset: 0x00348EEC
	public static string MethodsOfType(Type type, bool includeInfo = false)
	{
		string text = "";
		MethodInfo[] methods = type.GetMethods();
		for (int i = 0; i < methods.Length; i++)
		{
			if (includeInfo)
			{
				string str = text;
				MethodInfo methodInfo = methods[i];
				text = str + ((methodInfo != null) ? methodInfo.ToString() : null) + "\n";
			}
			else
			{
				text = text + methods[i].Name + "\n";
			}
		}
		return text;
	}
}
