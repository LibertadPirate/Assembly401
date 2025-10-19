using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200156E RID: 5486
public abstract class GClass2607
{
	// Token: 0x0600ADD2 RID: 44498 RVA: 0x0050AABC File Offset: 0x00508CBC
	public unsafe static void AddAmbientLightMT(ref SphericalHarmonicsL2 sh, Color ambient)
	{
		SphericalHarmonicsL2 sphericalHarmonicsL = sh;
		*(float*)(&sphericalHarmonicsL) += ambient.r;
		((float*)(&sphericalHarmonicsL))[(IntPtr)9 * 4 / (IntPtr)sizeof(SphericalHarmonicsL2)] += ambient.g;
		((float*)(&sphericalHarmonicsL))[(IntPtr)18 * 4 / (IntPtr)sizeof(SphericalHarmonicsL2)] += ambient.b;
		sh = sphericalHarmonicsL;
	}

	// Token: 0x0600ADD3 RID: 44499 RVA: 0x0050AB0C File Offset: 0x00508D0C
	public unsafe static void smethod_0(Vector3 v, Vector4* outsh)
	{
		Vector4 b = new Vector4(0.2820948f, 0.48860252f, 0.48860252f, 0.48860252f);
		Vector3 vector = Vector3.Scale(v, v);
		Vector4 a = new Vector4(1f, -v.y, v.z, -v.x);
		*outsh = Vector4.Scale(a, b);
		Vector4 b2 = new Vector4(1.0925485f, 1.0925485f, 0.9461747f, 1.0925485f);
		Vector4 a2 = new Vector4(v.x * v.y, -v.y * v.z, vector.z - 0.33333334f, -v.x * v.z);
		outsh[1] = Vector4.Scale(a2, b2);
		float num = (vector.x - vector.y) * 0.54627424f;
		outsh[2] = new Vector4(num, num, num, num);
	}

	// Token: 0x0600ADD4 RID: 44500 RVA: 0x0050AC08 File Offset: 0x00508E08
	public unsafe static void AddDirLightMT(ref SphericalHarmonicsL2 sh, Vector3 direction, Color color, float intensity)
	{
		color *= 2f * intensity;
		Vector4* ptr = stackalloc Vector4[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(Vector4))];
		GClass2607.smethod_0(direction, ptr);
		Color color2 = color * 2.956793f;
		*ptr = Vector4.Scale(*ptr, GClass2607.Vector4_0);
		ptr[1] = Vector4.Scale(ptr[1], GClass2607.Vector4_1);
		ptr[2].x *= GClass2607.Float_14[8];
		IntPtr intPtr = stackalloc byte[(UIntPtr)12];
		*intPtr = color2.r;
		*(intPtr + 4) = color2.g;
		*(intPtr + (IntPtr)2 * 4) = color2.b;
		float* rgb = intPtr;
		GClass2607.smethod_1(ref sh, ptr, rgb);
	}

	// Token: 0x0600ADD5 RID: 44501 RVA: 0x0050ACC8 File Offset: 0x00508EC8
	public unsafe static void smethod_1(ref SphericalHarmonicsL2 sh, Vector4* evaluatedDirection, float* rgb)
	{
		SphericalHarmonicsL2 sphericalHarmonicsL = sh;
		for (int i = 0; i < 3; i++)
		{
			SphericalHarmonicsL2* ptr = &sphericalHarmonicsL + (IntPtr)(9 * i) * 4 / (IntPtr)sizeof(SphericalHarmonicsL2);
			*(Vector4*)ptr += *evaluatedDirection * rgb[i];
			*(Vector4*)(ptr + (IntPtr)4 * 4 / (IntPtr)sizeof(SphericalHarmonicsL2)) += evaluatedDirection[1] * rgb[i];
			*(float*)(ptr + (IntPtr)8 * 4 / (IntPtr)sizeof(SphericalHarmonicsL2)) += evaluatedDirection[2].x * rgb[i];
		}
		sh = sphericalHarmonicsL;
	}

	// Token: 0x04008C64 RID: 35940
	[NonSerialized]
	public const int Int_0 = 3;

	// Token: 0x04008C65 RID: 35941
	[NonSerialized]
	public const int Int_1 = 9;

	// Token: 0x04008C66 RID: 35942
	[NonSerialized]
	public const int Int_2 = 27;

	// Token: 0x04008C67 RID: 35943
	[NonSerialized]
	public const int Int_3 = 7;

	// Token: 0x04008C68 RID: 35944
	[NonSerialized]
	public const int Int_4 = 3;

	// Token: 0x04008C69 RID: 35945
	[NonSerialized]
	public const float Float_0 = 3.1415927f;

	// Token: 0x04008C6A RID: 35946
	[NonSerialized]
	public const float Float_1 = 0.2820948f;

	// Token: 0x04008C6B RID: 35947
	[NonSerialized]
	public const float Float_2 = 0.48860252f;

	// Token: 0x04008C6C RID: 35948
	[NonSerialized]
	public const float Float_3 = 1.0925485f;

	// Token: 0x04008C6D RID: 35949
	[NonSerialized]
	public const float Float_4 = 0.9461747f;

	// Token: 0x04008C6E RID: 35950
	[NonSerialized]
	public const float Float_5 = 0.54627424f;

	// Token: 0x04008C6F RID: 35951
	[NonSerialized]
	public const float Float_6 = 0.33333334f;

	// Token: 0x04008C70 RID: 35952
	[NonSerialized]
	public const float Float_7 = 2.956793f;

	// Token: 0x04008C71 RID: 35953
	[NonSerialized]
	public static float Float_8 = Mathf.Sqrt(3.1415927f);

	// Token: 0x04008C72 RID: 35954
	[NonSerialized]
	public static float Float_9 = 1f / (2f * GClass2607.Float_8);

	// Token: 0x04008C73 RID: 35955
	[NonSerialized]
	public static float Float_10 = Mathf.Sqrt(3f) / (3f * GClass2607.Float_8);

	// Token: 0x04008C74 RID: 35956
	[NonSerialized]
	public static float Float_11 = Mathf.Sqrt(15f) / (8f * GClass2607.Float_8);

	// Token: 0x04008C75 RID: 35957
	[NonSerialized]
	public static float Float_12 = Mathf.Sqrt(5f) / (16f * GClass2607.Float_8);

	// Token: 0x04008C76 RID: 35958
	[NonSerialized]
	public static float Float_13 = 0.5f * GClass2607.Float_11;

	// Token: 0x04008C77 RID: 35959
	[NonSerialized]
	public static float[] Float_14 = new float[]
	{
		GClass2607.Float_9,
		-GClass2607.Float_10,
		GClass2607.Float_10,
		-GClass2607.Float_10,
		GClass2607.Float_11,
		-GClass2607.Float_11,
		GClass2607.Float_12,
		-GClass2607.Float_11,
		GClass2607.Float_13
	};

	// Token: 0x04008C78 RID: 35960
	[NonSerialized]
	public static Vector4 Vector4_0 = new Vector4(GClass2607.Float_14[0], GClass2607.Float_14[1], GClass2607.Float_14[2], GClass2607.Float_14[3]);

	// Token: 0x04008C79 RID: 35961
	[NonSerialized]
	public static Vector4 Vector4_1 = new Vector4(GClass2607.Float_14[4], GClass2607.Float_14[5], GClass2607.Float_14[6], GClass2607.Float_14[7]);

	// Token: 0x04008C7A RID: 35962
	[NonSerialized]
	public static float Float_15 = 2f * Mathf.Sqrt(3.1415927f) * GClass2607.Float_14[0];
}
