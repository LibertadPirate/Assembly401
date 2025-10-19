using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using NLog;

// Token: 0x020001CD RID: 461
public class GClass399
{
	// Token: 0x1700027D RID: 637
	// (get) Token: 0x06000A79 RID: 2681 RVA: 0x0017C8C9 File Offset: 0x0017AAC9
	public static GClass399 Instance { get; } = new GClass399();

	// Token: 0x06000A7A RID: 2682 RVA: 0x0017C8D0 File Offset: 0x0017AAD0
	public GClass399()
	{
		this.Class384_0 = new GClass399.Class384();
	}

	// Token: 0x06000A7B RID: 2683 RVA: 0x0017C8E3 File Offset: 0x0017AAE3
	public bool IsTraceEnable()
	{
		return this.Class384_0.IsEnabled(LogLevel.Trace);
	}

	// Token: 0x06000A7C RID: 2684 RVA: 0x0017C8F5 File Offset: 0x0017AAF5
	public bool IsDebugEnable()
	{
		return this.Class384_0.IsEnabled(LogLevel.Debug);
	}

	// Token: 0x06000A7D RID: 2685 RVA: 0x0017C907 File Offset: 0x0017AB07
	public void LogErrorEditor(string str)
	{
	}

	// Token: 0x06000A7E RID: 2686 RVA: 0x0017C909 File Offset: 0x0017AB09
	public void LogException(Exception e)
	{
		this.Class384_0.LogException(e);
	}

	// Token: 0x06000A7F RID: 2687 RVA: 0x0017C917 File Offset: 0x0017AB17
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	public void LogError(string format, params object[] args)
	{
		this.Class384_0.LogError(format, args);
	}

	// Token: 0x06000A80 RID: 2688 RVA: 0x0017C926 File Offset: 0x0017AB26
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	public void LogWarn(string format, params object[] args)
	{
		this.Class384_0.LogWarn(format, args);
	}

	// Token: 0x06000A81 RID: 2689 RVA: 0x0017C935 File Offset: 0x0017AB35
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	public void LogInfo(string format, params object[] args)
	{
		this.Class384_0.LogInfo(format, args);
	}

	// Token: 0x06000A82 RID: 2690 RVA: 0x0017C944 File Offset: 0x0017AB44
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	public void LogDebug(string format, params object[] args)
	{
		this.Class384_0.LogDebug(format, args);
	}

	// Token: 0x06000A83 RID: 2691 RVA: 0x0017C953 File Offset: 0x0017AB53
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	public void LogTrace(string format, params object[] args)
	{
		this.Class384_0.LogTrace(format, args);
	}

	// Token: 0x040008BC RID: 2236
	[NonSerialized]
	public GClass399.Class384 Class384_0;

	// Token: 0x040008BD RID: 2237
	[CompilerGenerated]
	[NonSerialized]
	public static GClass399 Gclass399_0;

	// Token: 0x02002228 RID: 8744
	public class Class384 : LoggerClass
	{
		// Token: 0x06010D94 RID: 69012 RVA: 0x0022F2A7 File Offset: 0x0022D4A7
		public Class384() : base("aiMapSettingsData", LoggerMode.Add, false)
		{
		}
	}
}
