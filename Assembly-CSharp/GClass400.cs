using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using NLog;

// Token: 0x020001CF RID: 463
public class GClass400
{
	// Token: 0x17000280 RID: 640
	// (get) Token: 0x06000A8A RID: 2698 RVA: 0x0017C9A9 File Offset: 0x0017ABA9
	public static GClass399 Instance { get; } = new GClass399();

	// Token: 0x06000A8B RID: 2699 RVA: 0x0017C9B0 File Offset: 0x0017ABB0
	public GClass400()
	{
		this.Class385_0 = new GClass400.Class385();
	}

	// Token: 0x06000A8C RID: 2700 RVA: 0x0017C9C3 File Offset: 0x0017ABC3
	public bool IsTraceEnable()
	{
		return this.Class385_0.IsEnabled(LogLevel.Trace);
	}

	// Token: 0x06000A8D RID: 2701 RVA: 0x0017C9D5 File Offset: 0x0017ABD5
	public bool IsDebugEnable()
	{
		return this.Class385_0.IsEnabled(LogLevel.Debug);
	}

	// Token: 0x06000A8E RID: 2702 RVA: 0x0017C9E7 File Offset: 0x0017ABE7
	public void LogErrorEditor(string str)
	{
	}

	// Token: 0x06000A8F RID: 2703 RVA: 0x0017C9E9 File Offset: 0x0017ABE9
	public void LogException(Exception e)
	{
		this.Class385_0.LogException(e);
	}

	// Token: 0x06000A90 RID: 2704 RVA: 0x0017C9F7 File Offset: 0x0017ABF7
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	public void LogError(string format, params object[] args)
	{
		this.Class385_0.LogError(format, args);
	}

	// Token: 0x06000A91 RID: 2705 RVA: 0x0017CA06 File Offset: 0x0017AC06
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	public void LogWarn(string format, params object[] args)
	{
		this.Class385_0.LogWarn(format, args);
	}

	// Token: 0x06000A92 RID: 2706 RVA: 0x0017CA15 File Offset: 0x0017AC15
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	public void LogInfo(string format, params object[] args)
	{
		this.Class385_0.LogInfo(format, args);
	}

	// Token: 0x06000A93 RID: 2707 RVA: 0x0017CA24 File Offset: 0x0017AC24
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	public void LogDebug(string format, params object[] args)
	{
		this.Class385_0.LogDebug(format, args);
	}

	// Token: 0x06000A94 RID: 2708 RVA: 0x0017CA33 File Offset: 0x0017AC33
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	public void LogTrace(string format, params object[] args)
	{
		this.Class385_0.LogTrace(format, args);
	}

	// Token: 0x040008C0 RID: 2240
	[NonSerialized]
	public GClass400.Class385 Class385_0;

	// Token: 0x040008C1 RID: 2241
	[CompilerGenerated]
	[NonSerialized]
	public static GClass399 Gclass399_0;

	// Token: 0x02002229 RID: 8745
	public class Class385 : LoggerClass
	{
		// Token: 0x06010D95 RID: 69013 RVA: 0x0022F2B6 File Offset: 0x0022D4B6
		public Class385() : base("aiMoveData", LoggerMode.Add, false)
		{
		}
	}
}
