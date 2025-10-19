using System;
using UnityEngine;

// Token: 0x020008B0 RID: 2224
public abstract class GClass975
{
	// Token: 0x06004870 RID: 18544 RVA: 0x001A8026 File Offset: 0x001A6226
	public static void smethod_0(ref int value, int size)
	{
		value %= size;
		if (value < 0)
		{
			value += size;
		}
	}

	// Token: 0x06004871 RID: 18545 RVA: 0x001A8039 File Offset: 0x001A6239
	public static void smethod_1(ref int x, ref int y, ref int z, int size)
	{
		GClass975.smethod_0(ref x, size);
		GClass975.smethod_0(ref y, size);
		GClass975.smethod_0(ref z, size);
	}

	// Token: 0x06004872 RID: 18546 RVA: 0x00399E84 File Offset: 0x00398084
	public static float smethod_2(int x, int y, int z)
	{
		int num = x + y * 31 + z * 41;
		num = (num << 13 ^ num);
		return 1f - (float)(num * (num * num * 15731 + 789221) + 1376312589 & int.MaxValue) / 1.0737418E+09f;
	}

	// Token: 0x06004873 RID: 18547 RVA: 0x001A8050 File Offset: 0x001A6250
	public static float smethod_3(float x)
	{
		return x * x * (3f - 2f * x);
	}

	// Token: 0x06004874 RID: 18548 RVA: 0x00399ED0 File Offset: 0x003980D0
	public static float smethod_4(float x, float y, float z, int size)
	{
		int num = (int)x;
		int num2 = (int)y;
		int num3 = (int)z;
		int x2 = num + 1;
		int y2 = num2 + 1;
		int z2 = num3 + 1;
		GClass975.smethod_1(ref num, ref num2, ref num3, size);
		GClass975.smethod_1(ref x2, ref y2, ref z2, size);
		float t = GClass975.smethod_3(x - (float)num);
		float t2 = GClass975.smethod_3(y - (float)num2);
		float t3 = GClass975.smethod_3(z - (float)num3);
		float a = Mathf.Lerp(GClass975.smethod_2(num, num2, num3), GClass975.smethod_2(x2, num2, num3), t);
		float a2 = Mathf.Lerp(GClass975.smethod_2(num, num2, z2), GClass975.smethod_2(x2, num2, z2), t);
		float b = Mathf.Lerp(GClass975.smethod_2(num, y2, num3), GClass975.smethod_2(x2, y2, num3), t);
		float b2 = Mathf.Lerp(GClass975.smethod_2(num, y2, z2), GClass975.smethod_2(x2, y2, z2), t);
		float a3 = Mathf.Lerp(a, b, t2);
		float b3 = Mathf.Lerp(a2, b2, t2);
		return Mathf.Lerp(a3, b3, t3);
	}

	// Token: 0x06004875 RID: 18549 RVA: 0x00399FB8 File Offset: 0x003981B8
	public static float[,,] smethod_5(int bSize, float roughness)
	{
		int num = 1 << bSize;
		float[,,] array = new float[num, num, num];
		float[] array2 = new float[bSize];
		int[] array3 = new int[bSize];
		float[] array4 = new float[bSize];
		float num2 = 0f;
		for (int i = 0; i < bSize; i++)
		{
			array3[i] = num / (1 << i);
			array2[i] = 1f / (float)array3[i];
			array4[i] = Mathf.Pow(roughness, (float)(bSize - i));
			num2 += array4[i];
		}
		num2 = 1f / num2;
		for (int j = 0; j < bSize; j++)
		{
			array4[j] *= num2;
		}
		for (int k = 0; k < num; k++)
		{
			for (int l = 0; l < num; l++)
			{
				for (int m = 0; m < num; m++)
				{
					float num3 = 0f;
					for (int n = 0; n < bSize; n++)
					{
						num3 += GClass975.smethod_4((float)m * array2[n], (float)l * array2[n], (float)k * array2[n], array3[n]) * array4[n];
					}
					num3 = num3 * 0.5f + 0.5f;
					array[m, l, k] = num3;
				}
			}
		}
		return array;
	}

	// Token: 0x06004876 RID: 18550 RVA: 0x0039A0FC File Offset: 0x003982FC
	public static Texture3D smethod_6(float[,,] map, int size)
	{
		Color32[] array = new Color32[size * size * size];
		int i = 0;
		int num = 0;
		while (i < size)
		{
			for (int j = 0; j < size; j++)
			{
				int k = 0;
				while (k < size)
				{
					byte b = (byte)(map[k, j, i] * 256f);
					array[num] = new Color32(b, b, b, b);
					k++;
					num++;
				}
			}
			i++;
		}
		Texture3D texture3D = new Texture3D(size, size, size, TextureFormat.Alpha8, false);
		texture3D.SetPixels32(array);
		texture3D.Apply();
		return texture3D;
	}

	// Token: 0x06004877 RID: 18551 RVA: 0x001A8063 File Offset: 0x001A6263
	public static Texture3D GetNoiseTexture3D(int bSize, float roughness)
	{
		return GClass975.smethod_6(GClass975.smethod_5(bSize, roughness), 1 << bSize);
	}
}
