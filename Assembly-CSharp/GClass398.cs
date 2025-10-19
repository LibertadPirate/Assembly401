using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using NLog;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020001CB RID: 459
public class GClass398
{
	// Token: 0x1700027B RID: 635
	// (get) Token: 0x06000A62 RID: 2658 RVA: 0x0017C7B0 File Offset: 0x0017A9B0
	public static GClass398 Instance { get; } = new GClass398();

	// Token: 0x06000A63 RID: 2659 RVA: 0x0017C7B7 File Offset: 0x0017A9B7
	public GClass398()
	{
		this.Class382_0 = new GClass398.Class382();
		this.Class383_0 = new GClass398.Class383();
	}

	// Token: 0x06000A64 RID: 2660 RVA: 0x0017C7D5 File Offset: 0x0017A9D5
	public bool IsTraceEnable()
	{
		return this.Class382_0.IsEnabled(LogLevel.Trace);
	}

	// Token: 0x06000A65 RID: 2661 RVA: 0x0017C7E7 File Offset: 0x0017A9E7
	public bool IsVisionLogEnabled(LogLevel level)
	{
		return this.Class383_0.IsEnabled(level);
	}

	// Token: 0x06000A66 RID: 2662 RVA: 0x002914EC File Offset: 0x0028F6EC
	public void LogCalculatePathFail(Vector3 from, Vector3 to)
	{
		if (this.IsTraceEnable())
		{
			string format = string.Format("Bot Calculate Path. from:{0} to:{1} fail", from, to);
			this.Class382_0.Log(LogLevel.Trace, format, Array.Empty<object>());
		}
	}

	// Token: 0x06000A67 RID: 2663 RVA: 0x0017C7F5 File Offset: 0x0017A9F5
	public void LogErrorEditor(string str)
	{
	}

	// Token: 0x06000A68 RID: 2664 RVA: 0x00291530 File Offset: 0x0028F730
	public void LogCalculatePath(Vector3 from, Vector3 to, NavMeshPathStatus status, int length)
	{
		if (this.Class382_0.IsEnabled(LogLevel.Trace) && status != NavMeshPathStatus.PathComplete)
		{
			string format = string.Format("Bot CalculatePath. from:{0} to:{1} complete. status:{2} lenght:{3}", new object[]
			{
				from,
				to,
				status.ToString(),
				length
			});
			this.Class382_0.Log(LogLevel.Trace, format, Array.Empty<object>());
		}
	}

	// Token: 0x06000A69 RID: 2665 RVA: 0x0017C7F7 File Offset: 0x0017A9F7
	public void LogException(Exception e)
	{
		this.Class382_0.LogException(e);
	}

	// Token: 0x06000A6A RID: 2666 RVA: 0x0017C805 File Offset: 0x0017AA05
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	[StringFormatMethod("format")]
	public void LogError(string format, params object[] args)
	{
		this.Class382_0.LogError(format, args);
	}

	// Token: 0x06000A6B RID: 2667 RVA: 0x0017C814 File Offset: 0x0017AA14
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	[StringFormatMethod("format")]
	public void LogWarn(string format, params object[] args)
	{
		this.Class382_0.LogWarn(format, args);
	}

	// Token: 0x06000A6C RID: 2668 RVA: 0x0017C823 File Offset: 0x0017AA23
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	[StringFormatMethod("format")]
	public void LogInfo(string format, params object[] args)
	{
		this.Class382_0.LogInfo(format, args);
	}

	// Token: 0x06000A6D RID: 2669 RVA: 0x0017C832 File Offset: 0x0017AA32
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	[StringFormatMethod("format")]
	public void LogDebug(string format, params object[] args)
	{
		this.Class382_0.LogDebug(format, args);
	}

	// Token: 0x06000A6E RID: 2670 RVA: 0x0017C841 File Offset: 0x0017AA41
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	[StringFormatMethod("format")]
	public void LogTrace(string format, params object[] args)
	{
		this.Class382_0.LogTrace(format, args);
	}

	// Token: 0x06000A6F RID: 2671 RVA: 0x0017C850 File Offset: 0x0017AA50
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	[StringFormatMethod("format")]
	public void LogVisionTrace(string format, params object[] args)
	{
		this.Class383_0.LogTrace(format, args);
	}

	// Token: 0x06000A70 RID: 2672 RVA: 0x0017C85F File Offset: 0x0017AA5F
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	[StringFormatMethod("format")]
	public void LogVisionDebug(string format, params object[] args)
	{
		this.Class383_0.LogDebug(format, args);
	}

	// Token: 0x06000A71 RID: 2673 RVA: 0x0017C86E File Offset: 0x0017AA6E
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	[StringFormatMethod("format")]
	public void LogVisionInfo(string format, params object[] args)
	{
		this.Class383_0.LogInfo(format, args);
	}

	// Token: 0x06000A72 RID: 2674 RVA: 0x0017C87D File Offset: 0x0017AA7D
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	[StringFormatMethod("format")]
	public void LogVisionError(string format, params object[] args)
	{
		this.Class383_0.LogError(format, args);
	}

	// Token: 0x06000A73 RID: 2675 RVA: 0x0017C88C File Offset: 0x0017AA8C
	[Conditional("DEBUG")]
	[Conditional("CONSOLE")]
	[Conditional("SERVER")]
	[StringFormatMethod("format")]
	public void LogVisionWarn(string format, params object[] args)
	{
		this.Class383_0.LogWarn(format, args);
	}

	// Token: 0x040008B8 RID: 2232
	[NonSerialized]
	public GClass398.Class382 Class382_0;

	// Token: 0x040008B9 RID: 2233
	[NonSerialized]
	public GClass398.Class383 Class383_0;

	// Token: 0x040008BA RID: 2234
	[CompilerGenerated]
	[NonSerialized]
	public static GClass398 Gclass398_0;

	// Token: 0x02002226 RID: 8742
	public class Class382 : LoggerClass
	{
		// Token: 0x06010D92 RID: 69010 RVA: 0x0022F289 File Offset: 0x0022D489
		public Class382() : base("aiData", LoggerMode.Add, false)
		{
		}
	}

	// Token: 0x02002227 RID: 8743
	public class Class383 : LoggerClass
	{
		// Token: 0x06010D93 RID: 69011 RVA: 0x0022F298 File Offset: 0x0022D498
		public Class383() : base("aiVision", LoggerMode.Add, false)
		{
		}
	}
}
