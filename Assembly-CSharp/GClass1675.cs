using System;
using UnityEngine;

// Token: 0x02000F25 RID: 3877
public abstract class GClass1675
{
	// Token: 0x060078A8 RID: 30888 RVA: 0x001C8F5E File Offset: 0x001C715E
	public static Vector3 WithX(this Vector3 source, float x)
	{
		return new Vector3(x, source.y, source.z);
	}

	// Token: 0x060078A9 RID: 30889 RVA: 0x001C8F72 File Offset: 0x001C7172
	public static Vector2 WithX(this Vector2 source, float x)
	{
		return new Vector2(x, source.y);
	}

	// Token: 0x060078AA RID: 30890 RVA: 0x001C8F80 File Offset: 0x001C7180
	public static Vector3 WithY(this Vector3 source, float y)
	{
		return new Vector3(source.x, y, source.z);
	}

	// Token: 0x060078AB RID: 30891 RVA: 0x001C8F94 File Offset: 0x001C7194
	public static Vector2 WithY(this Vector2 source, float y)
	{
		return new Vector2(source.x, y);
	}

	// Token: 0x060078AC RID: 30892 RVA: 0x001C8FA2 File Offset: 0x001C71A2
	public static Vector3 WithZ(this Vector3 source, float z)
	{
		return new Vector3(source.x, source.y, z);
	}

	// Token: 0x060078AD RID: 30893 RVA: 0x001C8FB6 File Offset: 0x001C71B6
	public static Vector3 XZ(this Vector3 source)
	{
		return new Vector3(source.x, 0f, source.z);
	}
}
