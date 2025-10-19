using System;
using Comfort.Common;
using UnityEngine;

// Token: 0x02001211 RID: 4625
public abstract class GClass2294
{
	// Token: 0x06009106 RID: 37126 RVA: 0x004B05E0 File Offset: 0x004AE7E0
	public static int Write(this byte[] buffer, Vector2 value, int offset = 0)
	{
		int num = offset;
		offset += buffer.Write(value.x, offset);
		offset += buffer.Write(value.y, offset);
		return offset - num;
	}

	// Token: 0x06009107 RID: 37127 RVA: 0x004B0618 File Offset: 0x004AE818
	public static int Write(this byte[] buffer, Vector3 value, int offset = 0)
	{
		int num = offset;
		offset += buffer.Write(value.x, offset);
		offset += buffer.Write(value.y, offset);
		offset += buffer.Write(value.z, offset);
		return offset - num;
	}

	// Token: 0x06009108 RID: 37128 RVA: 0x004B0664 File Offset: 0x004AE864
	public static int Write(this byte[] buffer, Vector4 value, int offset = 0)
	{
		int num = offset;
		offset += buffer.Write(value.x, offset);
		offset += buffer.Write(value.y, offset);
		offset += buffer.Write(value.z, offset);
		offset += buffer.Write(value.w, offset);
		return offset - num;
	}

	// Token: 0x06009109 RID: 37129 RVA: 0x004B06C4 File Offset: 0x004AE8C4
	public static int Write(this byte[] buffer, Quaternion value, int offset = 0)
	{
		int num = offset;
		offset += buffer.Write(value.x, offset);
		offset += buffer.Write(value.y, offset);
		offset += buffer.Write(value.z, offset);
		offset += buffer.Write(value.w, offset);
		return offset - num;
	}

	// Token: 0x0600910A RID: 37130 RVA: 0x004B0724 File Offset: 0x004AE924
	public static Vector2 ReadVector2(this byte[] buffer, ref int offset)
	{
		return new Vector2
		{
			x = buffer.ReadSingle(ref offset),
			y = buffer.ReadSingle(ref offset)
		};
	}

	// Token: 0x0600910B RID: 37131 RVA: 0x004B0758 File Offset: 0x004AE958
	public static Vector3 ReadVector3(this byte[] buffer, ref int offset)
	{
		return new Vector3
		{
			x = buffer.ReadSingle(ref offset),
			y = buffer.ReadSingle(ref offset),
			z = buffer.ReadSingle(ref offset)
		};
	}

	// Token: 0x0600910C RID: 37132 RVA: 0x004B0798 File Offset: 0x004AE998
	public static Vector4 ReadVector4(this byte[] buffer, ref int offset)
	{
		return new Vector4
		{
			x = buffer.ReadSingle(ref offset),
			y = buffer.ReadSingle(ref offset),
			z = buffer.ReadSingle(ref offset),
			w = buffer.ReadSingle(ref offset)
		};
	}

	// Token: 0x0600910D RID: 37133 RVA: 0x004B07E8 File Offset: 0x004AE9E8
	public static Quaternion ReadQuaternion(this byte[] buffer, ref int offset)
	{
		return new Quaternion
		{
			x = buffer.ReadSingle(ref offset),
			y = buffer.ReadSingle(ref offset),
			z = buffer.ReadSingle(ref offset),
			w = buffer.ReadSingle(ref offset)
		};
	}

	// Token: 0x0600910E RID: 37134 RVA: 0x004B0838 File Offset: 0x004AEA38
	public static int Write(this byte[] buffer, string str, int offset)
	{
		int num = offset;
		offset += buffer.Write(str.Length, offset);
		int num2 = str.Length * 2;
		Buffer.BlockCopy(str.ToCharArray(), 0, buffer, offset, num2);
		offset += num2;
		return offset - num;
	}

	// Token: 0x0600910F RID: 37135 RVA: 0x004B087C File Offset: 0x004AEA7C
	public static string ReadString(this byte[] buffer, ref int offset)
	{
		int num = buffer.ReadInt32(ref offset);
		char[] array = new char[num];
		int num2 = num * 2;
		Buffer.BlockCopy(buffer, offset, array, 0, num2);
		offset += num2;
		return new string(array);
	}
}
