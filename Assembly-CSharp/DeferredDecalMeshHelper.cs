using System;
using DeferredDecals;
using UnityEngine;

// Token: 0x02000873 RID: 2163
public class DeferredDecalMeshHelper : MonoBehaviour
{
	// Token: 0x060045EB RID: 17899 RVA: 0x00386E64 File Offset: 0x00385064
	public static void GenerateTrigs(int[] array)
	{
		int num = array.Length / 36;
		if (array.Length % 36 != 0)
		{
			throw new Exception(string.Concat(new string[]
			{
				"Wrong array size: ",
				array.Length.ToString(),
				". It should be divisible by TrigsInCube (",
				36.ToString(),
				")."
			}));
		}
		for (int i = 0; i < num; i++)
		{
			int num2 = i * 24;
			for (int j = 0; j < 6; j++)
			{
				int num3 = i * 6 * 6 + j * 6;
				int num4 = 4 * j + num2;
				array[num3] = num4 + 3;
				array[num3 + 1] = num4;
				array[num3 + 2] = num4 + 1;
				array[num3 + 3] = num4 + 3;
				array[num3 + 4] = num4 + 1;
				array[num3 + 5] = num4 + 2;
			}
		}
	}

	// Token: 0x060045EC RID: 17900 RVA: 0x00386F34 File Offset: 0x00385134
	public static Vector4[] GenerateTangents(Vector4[] array, DeferredDecalRenderer.SingleDecal decal)
	{
		int num = UnityEngine.Random.Range(0, decal.TileSheetColumns);
		int num2 = UnityEngine.Random.Range(0, decal.TileSheetRows);
		Vector4 value = new Vector4((float)num2 * decal.TileUSize, (float)num * decal.TileVSize, (float)num2 * decal.TileUSize + decal.TileUSize, (float)num * decal.TileVSize + decal.TileVSize);
		return array.FillWith(value);
	}

	// Token: 0x060045ED RID: 17901 RVA: 0x00386F9C File Offset: 0x0038519C
	public static Vector3[] GenerateVerts(Vector3[] a, Vector3 position, Vector3 size, Vector3 right, Vector3 up, Vector3 fwd)
	{
		Vector3 vector = position - right * size.x - up * size.y + fwd * size.z;
		Vector3 vector2 = position + right * size.x - up * size.y + fwd * size.z;
		Vector3 vector3 = position + right * size.x - up * size.y - fwd * size.z;
		Vector3 vector4 = position - right * size.x - up * size.y - fwd * size.z;
		Vector3 vector5 = position - right * size.x + up * size.y + fwd * size.z;
		Vector3 vector6 = position + right * size.x + up * size.y + fwd * size.z;
		Vector3 vector7 = position + right * size.x + up * size.y - fwd * size.z;
		Vector3 vector8 = position - right * size.x + up * size.y - fwd * size.z;
		a[0] = vector;
		a[1] = vector2;
		a[2] = vector3;
		a[3] = vector4;
		a[4] = vector8;
		a[5] = vector5;
		a[6] = vector;
		a[7] = vector4;
		a[8] = vector5;
		a[9] = vector6;
		a[10] = vector2;
		a[11] = vector;
		a[12] = vector7;
		a[13] = vector8;
		a[14] = vector4;
		a[15] = vector3;
		a[16] = vector6;
		a[17] = vector7;
		a[18] = vector3;
		a[19] = vector2;
		a[20] = vector8;
		a[21] = vector7;
		a[22] = vector6;
		a[23] = vector5;
		return a;
	}

	// Token: 0x04003A73 RID: 14963
	public const int VertsInCube = 24;

	// Token: 0x04003A74 RID: 14964
	public const int TrigsInCube = 36;

	// Token: 0x04003A75 RID: 14965
	public const int CubeSides = 6;
}
