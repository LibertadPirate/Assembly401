using System;

// Token: 0x02000689 RID: 1673
public abstract class GClass813
{
	// Token: 0x060037A4 RID: 14244 RVA: 0x0019BC21 File Offset: 0x00199E21
	public static void LogErrorFormat(string format, params object[] args)
	{
		GClass812.LogErrorFormat(format, args);
	}

	// Token: 0x060037A5 RID: 14245 RVA: 0x0019BC2A File Offset: 0x00199E2A
	public static void LogError(string message)
	{
		GClass812.LogError(message);
	}

	// Token: 0x060037A6 RID: 14246 RVA: 0x0019BC32 File Offset: 0x00199E32
	public static void LogWarningFormat(string format, params object[] args)
	{
		GClass812.LogWarningFormat(format, args);
	}

	// Token: 0x060037A7 RID: 14247 RVA: 0x0019BC3B File Offset: 0x00199E3B
	public static void LogWarning(string message)
	{
		GClass812.LogWarning(message);
	}
}
