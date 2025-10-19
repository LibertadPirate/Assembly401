using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using NLog;

// Token: 0x020001C9 RID: 457
public class GClass396
{
	// Token: 0x17000279 RID: 633
	// (get) Token: 0x06000A52 RID: 2642 RVA: 0x0017C6C4 File Offset: 0x0017A8C4
	public static GClass396 Instance { get; } = new GClass396();

	// Token: 0x06000A53 RID: 2643 RVA: 0x0017C6CB File Offset: 0x0017A8CB
	public GClass396()
	{
		this.Class381_0 = new GClass396.Class381();
	}

	// Token: 0x06000A54 RID: 2644 RVA: 0x0017C6DE File Offset: 0x0017A8DE
	public bool IsTraceEnable()
	{
		return this.Class381_0.IsEnabled(LogLevel.Trace);
	}

	// Token: 0x06000A55 RID: 2645 RVA: 0x0017C6F0 File Offset: 0x0017A8F0
	public bool IsDebugEnable()
	{
		return this.Class381_0.IsEnabled(LogLevel.Debug);
	}

	// Token: 0x06000A56 RID: 2646 RVA: 0x0017C702 File Offset: 0x0017A902
	public void LogErrorEditor(string str)
	{
	}

	// Token: 0x06000A57 RID: 2647 RVA: 0x0017C704 File Offset: 0x0017A904
	public void LogException(Exception e)
	{
		this.Class381_0.LogException(e);
	}

	// Token: 0x06000A58 RID: 2648 RVA: 0x0017C712 File Offset: 0x0017A912
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	public void LogError(string format, params object[] args)
	{
		this.Class381_0.LogError(format, args);
	}

	// Token: 0x06000A59 RID: 2649 RVA: 0x0017C721 File Offset: 0x0017A921
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	public void LogWarn(string format, params object[] args)
	{
		this.Class381_0.LogWarn(format, args);
	}

	// Token: 0x06000A5A RID: 2650 RVA: 0x0017C730 File Offset: 0x0017A930
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	public void LogInfo(string format, params object[] args)
	{
		this.Class381_0.LogInfo(format, args);
	}

	// Token: 0x06000A5B RID: 2651 RVA: 0x0017C73F File Offset: 0x0017A93F
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	public void LogDebug(string format, params object[] args)
	{
		this.Class381_0.LogDebug(format, args);
	}

	// Token: 0x06000A5C RID: 2652 RVA: 0x0017C74E File Offset: 0x0017A94E
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	public void LogTrace(string format, params object[] args)
	{
		this.Class381_0.LogTrace(format, args);
	}

	// Token: 0x040008B2 RID: 2226
	[NonSerialized]
	public GClass396.Class381 Class381_0;

	// Token: 0x040008B3 RID: 2227
	[CompilerGenerated]
	[NonSerialized]
	public static GClass396 Gclass396_0;

	// Token: 0x02002225 RID: 8741
	public class Class381 : LoggerClass
	{
		// Token: 0x06010D91 RID: 69009 RVA: 0x0022F27A File Offset: 0x0022D47A
		public Class381() : base("aiCoversData", LoggerMode.Add, false)
		{
		}
	}
}
