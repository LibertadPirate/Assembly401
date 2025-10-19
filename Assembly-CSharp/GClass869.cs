using System;

// Token: 0x020006CC RID: 1740
public class GClass869
{
	// Token: 0x060039C8 RID: 14792 RVA: 0x0019DA4A File Offset: 0x0019BC4A
	public static float Floor(float value, int decimals = 0)
	{
		return GClass869.smethod_0(value, decimals, new Func<double, double>(Math.Floor));
	}

	// Token: 0x060039C9 RID: 14793 RVA: 0x0019DA5F File Offset: 0x0019BC5F
	public static float Ceil(float value, int decimals = 0)
	{
		return GClass869.smethod_0(value, decimals, new Func<double, double>(Math.Ceiling));
	}

	// Token: 0x060039CA RID: 14794 RVA: 0x0019DA74 File Offset: 0x0019BC74
	public static float Round(float value, int decimals = 0)
	{
		return GClass869.smethod_0(value, decimals, new Func<double, double>(Math.Round));
	}

	// Token: 0x060039CB RID: 14795 RVA: 0x003513E4 File Offset: 0x0034F5E4
	public static float smethod_0(float value, int decimals, Func<double, double> rounder)
	{
		double num = Math.Pow(10.0, (double)decimals);
		return (float)(rounder((double)(value * (float)num)) / num);
	}
}
