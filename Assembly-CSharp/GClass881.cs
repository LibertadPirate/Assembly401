using System;
using System.IO;
using UnityEngine;

// Token: 0x020006F5 RID: 1781
public abstract class GClass881
{
	// Token: 0x06003AA5 RID: 15013 RVA: 0x00354158 File Offset: 0x00352358
	public static void Write(this BinaryWriter writer, ushort[] val)
	{
		int num = (val == null) ? 0 : val.Length;
		writer.Write(num);
		for (int i = 0; i < num; i++)
		{
			writer.Write(val[i]);
		}
	}

	// Token: 0x06003AA6 RID: 15014 RVA: 0x0035418C File Offset: 0x0035238C
	public static ushort[] ReadUInt16Array(this BinaryReader reader)
	{
		int num = reader.ReadInt32();
		if (num == 0)
		{
			return Array.Empty<ushort>();
		}
		ushort[] array = new ushort[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = reader.ReadUInt16();
		}
		return array;
	}

	// Token: 0x06003AA7 RID: 15015 RVA: 0x0019E5F6 File Offset: 0x0019C7F6
	public static void Write(this BinaryWriter writer, Vector3 val)
	{
		writer.Write(val.x);
		writer.Write(val.y);
		writer.Write(val.z);
	}

	// Token: 0x06003AA8 RID: 15016 RVA: 0x003541C8 File Offset: 0x003523C8
	public static Vector3 ReadVector3(this BinaryReader reader)
	{
		Vector3 result;
		result.x = reader.ReadSingle();
		result.y = reader.ReadSingle();
		result.z = reader.ReadSingle();
		return result;
	}

	// Token: 0x06003AA9 RID: 15017 RVA: 0x0019E61C File Offset: 0x0019C81C
	public static void Write(this BinaryWriter writer, Quaternion val)
	{
		writer.Write(val.x);
		writer.Write(val.y);
		writer.Write(val.z);
		writer.Write(val.w);
	}

	// Token: 0x06003AAA RID: 15018 RVA: 0x00354200 File Offset: 0x00352400
	public static Quaternion ReadQuaternion(this BinaryReader reader)
	{
		Quaternion result;
		result.x = reader.ReadSingle();
		result.y = reader.ReadSingle();
		result.z = reader.ReadSingle();
		result.w = reader.ReadSingle();
		return result;
	}
}
