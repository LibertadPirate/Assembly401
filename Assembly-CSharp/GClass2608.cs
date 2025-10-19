using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200157C RID: 5500
public abstract class GClass2608
{
	// Token: 0x0600AE64 RID: 44644 RVA: 0x0050D124 File Offset: 0x0050B324
	static GClass2608()
	{
		UnityEngine.Random.InitState(14547);
		GClass2608.Float_0 = GClass2608.smethod_0(1024, 1f);
		UnityEngine.Random.InitState(97829);
		GClass2608.Float_1 = GClass2608.smethod_0(1024, 360f);
		UnityEngine.Random.InitState(567813);
		GClass2608.Vector3_0 = GClass2608.smethod_1(1024, new Func<Vector3>(GClass2608.Class2119.class2119_0.method_0));
		UnityEngine.Random.InitState(34572);
		GClass2608.Vector3_1 = GClass2608.smethod_1(1024, new Func<Vector3>(GClass2608.Class2119.class2119_0.method_1));
		UnityEngine.Random.InitState(12578);
		GClass2608.Vector3_2 = GClass2608.smethod_1(1024, new Func<Vector3>(GClass2608.Class2119.class2119_0.method_2));
		GClass2608.Vector3_3 = GClass2608.smethod_1(1024, new Func<Vector3>(GClass2608.Class2119.class2119_0.method_3));
	}

	// Token: 0x0600AE65 RID: 44645 RVA: 0x001EBFDD File Offset: 0x001EA1DD
	public static int Int()
	{
		GClass2608.Int_0 ^= GClass2608.Int_0 << 7;
		GClass2608.Int_0 ^= GClass2608.Int_0 >> 3;
		return GClass2608.Int_0;
	}

	// Token: 0x0600AE66 RID: 44646 RVA: 0x0050D21C File Offset: 0x0050B41C
	public static int Int(int max)
	{
		if (max == 0)
		{
			return 0;
		}
		GClass2608.Int_0 ^= GClass2608.Int_0 << 7;
		GClass2608.Int_0 ^= GClass2608.Int_0 >> 3;
		return ((GClass2608.Int_0 < 0) ? (-GClass2608.Int_0) : GClass2608.Int_0) % max;
	}

	// Token: 0x0600AE67 RID: 44647 RVA: 0x001EC008 File Offset: 0x001EA208
	public static int RandomizeInt(int input)
	{
		input++;
		input ^= input << 7;
		input ^= input >> 3;
		if (input >= 0)
		{
			return input;
		}
		return -input;
	}

	// Token: 0x0600AE68 RID: 44648 RVA: 0x001EC02B File Offset: 0x001EA22B
	public static int Int(int input, int start, int diapazone)
	{
		if (diapazone == 0)
		{
			return start;
		}
		input ^= input << 7;
		input ^= input >> 3;
		return start + ((input < 0) ? (-input) : input) % diapazone;
	}

	// Token: 0x0600AE69 RID: 44649 RVA: 0x001EC051 File Offset: 0x001EA251
	public static int Int(int start, int diapazone)
	{
		GClass2608.Int_0 ^= GClass2608.Int_0 << 7;
		GClass2608.Int_0 ^= GClass2608.Int_0 >> 3;
		return start + ((GClass2608.Int_0 < 0) ? (-GClass2608.Int_0) : GClass2608.Int_0) % diapazone;
	}

	// Token: 0x0600AE6A RID: 44650 RVA: 0x001EC090 File Offset: 0x001EA290
	public static uint Uint()
	{
		GClass2608.Uint_0 ^= GClass2608.Uint_0 << 7;
		GClass2608.Uint_0 ^= GClass2608.Uint_0 >> 3;
		return GClass2608.Uint_0;
	}

	// Token: 0x0600AE6B RID: 44651 RVA: 0x001EC0BB File Offset: 0x001EA2BB
	public static float Float(int input)
	{
		if (input < 0)
		{
			input = -input;
		}
		return GClass2608.Float_0[input % 1024];
	}

	// Token: 0x0600AE6C RID: 44652 RVA: 0x0050D26C File Offset: 0x0050B46C
	public static float Range(int input, float start, float max)
	{
		float num = max - start;
		if (num <= 0f)
		{
			return start;
		}
		input ^= input << 7;
		input ^= input >> 3;
		int num2 = (input < 0) ? (-input) : input;
		return start + (float)num2 * 4.656613E-10f * num;
	}

	// Token: 0x0600AE6D RID: 44653 RVA: 0x001EC0D4 File Offset: 0x001EA2D4
	public static float Float()
	{
		if (--GClass2608.Int_1 < 0)
		{
			GClass2608.Int_1 = 1023;
		}
		return GClass2608.Float_0[GClass2608.Int_1];
	}

	// Token: 0x0600AE6E RID: 44654 RVA: 0x001EC0FB File Offset: 0x001EA2FB
	public static float FloatRotation()
	{
		if (--GClass2608.Int_1 < 0)
		{
			GClass2608.Int_1 = 1023;
		}
		return GClass2608.Float_1[GClass2608.Int_1];
	}

	// Token: 0x0600AE6F RID: 44655 RVA: 0x001EC122 File Offset: 0x001EA322
	public static Vector3 VectorNormalized()
	{
		if (--GClass2608.Int_1 < 0)
		{
			GClass2608.Int_1 = 1023;
		}
		return GClass2608.Vector3_0[GClass2608.Int_1];
	}

	// Token: 0x0600AE70 RID: 44656 RVA: 0x001EC14D File Offset: 0x001EA34D
	public static Vector3 VectorHemisphere()
	{
		if (--GClass2608.Int_1 < 0)
		{
			GClass2608.Int_1 = 1023;
		}
		return GClass2608.Vector3_1[GClass2608.Int_1];
	}

	// Token: 0x0600AE71 RID: 44657 RVA: 0x001EC178 File Offset: 0x001EA378
	public static Vector3 Cone60()
	{
		if (--GClass2608.Int_1 < 0)
		{
			GClass2608.Int_1 = 1023;
		}
		return GClass2608.Vector3_3[GClass2608.Int_1];
	}

	// Token: 0x0600AE72 RID: 44658 RVA: 0x001EC1A3 File Offset: 0x001EA3A3
	public static Vector3 VectorCircle()
	{
		if (--GClass2608.Int_1 < 0)
		{
			GClass2608.Int_1 = 1023;
		}
		return GClass2608.Vector3_2[GClass2608.Int_1];
	}

	// Token: 0x0600AE73 RID: 44659 RVA: 0x0050D2B0 File Offset: 0x0050B4B0
	public static float[] smethod_0(int length, float mult = 1f)
	{
		float[] array = new float[length];
		if (mult == 1f)
		{
			for (int i = 0; i < length; i++)
			{
				array[i] = UnityEngine.Random.value;
			}
		}
		else
		{
			for (int j = 0; j < length; j++)
			{
				array[j] = UnityEngine.Random.value * mult;
			}
		}
		return array;
	}

	// Token: 0x0600AE74 RID: 44660 RVA: 0x0050D2FC File Offset: 0x0050B4FC
	public static Vector3[] smethod_1(int length, Func<Vector3> func)
	{
		Vector3[] array = new Vector3[length];
		for (int i = 0; i < length; i++)
		{
			array[i] = func();
		}
		return array;
	}

	// Token: 0x04008D58 RID: 36184
	[NonSerialized]
	public static int Int_0 = 242313459;

	// Token: 0x04008D59 RID: 36185
	[NonSerialized]
	public static uint Uint_0 = 242313459U;

	// Token: 0x04008D5A RID: 36186
	[NonSerialized]
	public static int Int_1;

	// Token: 0x04008D5B RID: 36187
	[NonSerialized]
	public const int Int_2 = 1024;

	// Token: 0x04008D5C RID: 36188
	[NonSerialized]
	public static float[] Float_0;

	// Token: 0x04008D5D RID: 36189
	[NonSerialized]
	public static Vector3[] Vector3_0;

	// Token: 0x04008D5E RID: 36190
	[NonSerialized]
	public static Vector3[] Vector3_1;

	// Token: 0x04008D5F RID: 36191
	[NonSerialized]
	public static Vector3[] Vector3_2;

	// Token: 0x04008D60 RID: 36192
	[NonSerialized]
	public static Vector3[] Vector3_3;

	// Token: 0x04008D61 RID: 36193
	[NonSerialized]
	public static float[] Float_1;

	// Token: 0x04008D62 RID: 36194
	[NonSerialized]
	public const float Float_2 = 4.656613E-10f;

	// Token: 0x02002EF8 RID: 12024
	public class GClass2609
	{
		// Token: 0x060137CF RID: 79823 RVA: 0x0024BA12 File Offset: 0x00249C12
		public GClass2609(int maxRandom)
		{
			this.Int_1 = maxRandom;
		}

		// Token: 0x060137D0 RID: 79824 RVA: 0x006CC570 File Offset: 0x006CA770
		public int Get()
		{
			GClass2608.Int_0 ^= GClass2608.Int_0 << 7;
			GClass2608.Int_0 ^= GClass2608.Int_0 >> 3;
			int num = ((GClass2608.Int_0 < 0) ? (-GClass2608.Int_0) : GClass2608.Int_0) % this.Int_1;
			if (num == this.Int_0)
			{
				num++;
			}
			this.Int_0 = num;
			return num % this.Int_1;
		}

		// Token: 0x040103CD RID: 66509
		[NonSerialized]
		public int Int_0;

		// Token: 0x040103CE RID: 66510
		[NonSerialized]
		public int Int_1;
	}

	// Token: 0x02002EF9 RID: 12025
	public class GClass2610
	{
		// Token: 0x060137D1 RID: 79825 RVA: 0x0024BA21 File Offset: 0x00249C21
		public float Float()
		{
			return GClass2608.Float_0[this.Int(1024)];
		}

		// Token: 0x060137D2 RID: 79826 RVA: 0x0024BA34 File Offset: 0x00249C34
		public Vector3 VectorNormalized()
		{
			return GClass2608.Vector3_0[this.Int(1024)];
		}

		// Token: 0x060137D3 RID: 79827 RVA: 0x006CC5DC File Offset: 0x006CA7DC
		public int Int(int max)
		{
			if (max == 0)
			{
				return 0;
			}
			this.Seed ^= this.Seed << 7;
			this.Seed ^= this.Seed >> 3;
			return ((this.Seed < 0) ? (-this.Seed) : this.Seed) % max;
		}

		// Token: 0x060137D4 RID: 79828 RVA: 0x006CC634 File Offset: 0x006CA834
		public int Range(int start, int max)
		{
			this.Seed ^= this.Seed << 7;
			this.Seed ^= this.Seed >> 3;
			int num = max - start;
			return start + ((this.Seed < 0) ? (-this.Seed) : this.Seed) % num;
		}

		// Token: 0x060137D5 RID: 79829 RVA: 0x006CC68C File Offset: 0x006CA88C
		public float Range(float start, float max)
		{
			this.Seed ^= this.Seed << 7;
			this.Seed ^= this.Seed >> 3;
			int num = (this.Seed < 0) ? (-this.Seed) : this.Seed;
			float num2 = max - start;
			return start + (float)num * 4.656613E-10f * num2;
		}

		// Token: 0x060137D6 RID: 79830 RVA: 0x006CC6EC File Offset: 0x006CA8EC
		public float Value01()
		{
			this.Seed ^= this.Seed << 7;
			this.Seed ^= this.Seed >> 3;
			return (float)((this.Seed < 0) ? (-(float)this.Seed) : this.Seed) * 4.656613E-10f;
		}

		// Token: 0x040103CF RID: 66511
		public int Seed = 242313459;
	}

	// Token: 0x02002EFA RID: 12026
	[CompilerGenerated]
	[Serializable]
	public class Class2119
	{
		// Token: 0x060137DA RID: 79834 RVA: 0x0024BA72 File Offset: 0x00249C72
		public Vector3 method_0()
		{
			return UnityEngine.Random.onUnitSphere;
		}

		// Token: 0x060137DB RID: 79835 RVA: 0x006CC744 File Offset: 0x006CA944
		public Vector3 method_1()
		{
			Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
			if (insideUnitSphere.y < 0f)
			{
				insideUnitSphere.y = -insideUnitSphere.y;
			}
			insideUnitSphere.y += 0.3f;
			return insideUnitSphere.normalized;
		}

		// Token: 0x060137DC RID: 79836 RVA: 0x006CC78C File Offset: 0x006CA98C
		public Vector3 method_2()
		{
			Vector2 normalized = new Vector2(0.5f - UnityEngine.Random.value, 0.5f - UnityEngine.Random.value).normalized;
			return new Vector3(normalized.x, 0f, normalized.y);
		}

		// Token: 0x060137DD RID: 79837 RVA: 0x0024BA79 File Offset: 0x00249C79
		public Vector3 method_3()
		{
			return Quaternion.Euler(UnityEngine.Random.Range(-60f, 60f), UnityEngine.Random.value * 360f, 0f) * Vector3.up;
		}

		// Token: 0x040103D0 RID: 66512
		public static readonly GClass2608.Class2119 class2119_0 = new GClass2608.Class2119();
	}
}
