using System;

// Token: 0x02000516 RID: 1302
public abstract class GClass640
{
	// Token: 0x06002AE2 RID: 10978 RVA: 0x001933AF File Offset: 0x001915AF
	public static void LogMemoryConsumption(string mark)
	{
	}

	// Token: 0x06002AE3 RID: 10979 RVA: 0x00321CF8 File Offset: 0x0031FEF8
	public static string smethod_0(long value)
	{
		double num = (double)value / 1000000.0;
		if (num < 0.0)
		{
			return num.ToString("0.###");
		}
		return ((long)num).ToString("#,##0");
	}

	// Token: 0x04002227 RID: 8743
	[NonSerialized]
	public static GClass827.GStruct50 Gstruct50_0;
}
