using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000BCA RID: 3018
public abstract class GClass1225
{
	// Token: 0x06005E05 RID: 24069 RVA: 0x001B6D98 File Offset: 0x001B4F98
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int FlattenXYZ(int x, int y, int z, Vector3 cellCount)
	{
		return Mathf.CeilToInt((float)z * cellCount.x * cellCount.y + (float)y * cellCount.x + (float)x);
	}

	// Token: 0x06005E06 RID: 24070 RVA: 0x001B6DBC File Offset: 0x001B4FBC
	public static int FlattenXYZDouble(int x, int y, int z, Vector3 cellCount)
	{
		return (int)Math.Ceiling((double)z * (double)cellCount.x * (double)cellCount.y + (double)y * (double)cellCount.x + (double)x);
	}

	// Token: 0x06005E07 RID: 24071 RVA: 0x001B6DE4 File Offset: 0x001B4FE4
	public static void UnflattenToXYZ(int index, out int x, out int y, out int z, Vector3 cellCount)
	{
		x = index % (int)cellCount.x;
		y = index / (int)cellCount.x % (int)cellCount.y;
		z = index / ((int)cellCount.x * (int)cellCount.y);
	}

	// Token: 0x06005E08 RID: 24072 RVA: 0x001B6E1C File Offset: 0x001B501C
	public static bool IsXYZInBounds(int x, int y, int z, Vector3 cellCount)
	{
		return x >= 0 && y >= 0 && z >= 0 && ((float)x < cellCount.x && (float)y < cellCount.y && (float)z < cellCount.z);
	}

	// Token: 0x06005E09 RID: 24073 RVA: 0x001B6E4D File Offset: 0x001B504D
	public static int CalculateNumberOfCells(Vector3 scale, Vector3 cellSize)
	{
		return Mathf.CeilToInt(scale.x / cellSize.x) * Mathf.CeilToInt(scale.y / cellSize.y) * Mathf.CeilToInt(scale.z / cellSize.z);
	}

	// Token: 0x06005E0A RID: 24074 RVA: 0x001B6E87 File Offset: 0x001B5087
	public static Vector3 CalculateCellCount(Vector3 scale, Vector3 cellSize)
	{
		return new Vector3((float)Mathf.CeilToInt(scale.x / cellSize.x), (float)Mathf.CeilToInt(scale.y / cellSize.y), (float)Mathf.CeilToInt(scale.z / cellSize.z));
	}

	// Token: 0x06005E0B RID: 24075 RVA: 0x003F6EAC File Offset: 0x003F50AC
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int GetIndexForWorldPosNoOrientation(Vector3 worldPos, Vector3 gridOrigin, Vector3 gridScale, Vector3 cellCount, Vector3 cellSize, out bool isOutOfBounds)
	{
		worldPos = worldPos - gridOrigin + gridOrigin;
		Vector3 vector = worldPos - gridOrigin + 0.5f * gridScale;
		int num = (int)(vector.x / cellSize.x);
		int num2 = (int)(vector.y / cellSize.y);
		int num3 = (int)(vector.z / cellSize.z);
		int num4 = (int)Mathf.Clamp((float)num, 0f, cellCount.x - 1f);
		int num5 = (int)Mathf.Clamp((float)num2, 0f, cellCount.y - 1f);
		int num6 = (int)Mathf.Clamp((float)num3, 0f, cellCount.z - 1f);
		if (Mathf.Abs(num - num4) <= 2 && Mathf.Abs(num2 - num5) <= 2 && Mathf.Abs(num3 - num6) <= 2)
		{
			isOutOfBounds = false;
		}
		else
		{
			isOutOfBounds = true;
		}
		return GClass1225.FlattenXYZ(num4, num5, num6, cellCount);
	}

	// Token: 0x06005E0C RID: 24076 RVA: 0x003F6F98 File Offset: 0x003F5198
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int GetIndexForWorldPos(Vector3 worldPos, Vector3 gridOrigin, Quaternion gridCurrentOrientation, Vector3 gridScale, Quaternion gridBakeOrientation, Vector3 cellCount, Vector3 cellSize, out bool isOutOfBounds)
	{
		worldPos = Quaternion.Inverse(gridCurrentOrientation) * gridBakeOrientation * (worldPos - gridOrigin) + gridOrigin;
		worldPos = Quaternion.Inverse(gridBakeOrientation) * worldPos;
		Vector3 vector = worldPos - gridOrigin + 0.5f * gridScale;
		int num = (int)(vector.x / cellSize.x);
		int num2 = (int)(vector.y / cellSize.y);
		int num3 = (int)(vector.z / cellSize.z);
		int num4 = (int)Mathf.Clamp((float)num, 0f, cellCount.x - 1f);
		int num5 = (int)Mathf.Clamp((float)num2, 0f, cellCount.y - 1f);
		int num6 = (int)Mathf.Clamp((float)num3, 0f, cellCount.z - 1f);
		if (Mathf.Abs(num - num4) <= 2 && Mathf.Abs(num2 - num5) <= 2 && Mathf.Abs(num3 - num6) <= 2)
		{
			isOutOfBounds = false;
		}
		else
		{
			isOutOfBounds = true;
		}
		return GClass1225.FlattenXYZ(num4, num5, num6, cellCount);
	}
}
