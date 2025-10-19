using System;
using UnityEngine;

// Token: 0x0200068D RID: 1677
public abstract class GClass817
{
	// Token: 0x060037B9 RID: 14265 RVA: 0x0019BCDF File Offset: 0x00199EDF
	public static void DebugLogsEnabled(bool enabled)
	{
		if (GClass817.IsDebugLogEnabled() == enabled)
		{
			return;
		}
		Debug.Log(enabled ? "ENABLE all LOGs" : "DISABLE all LOGs");
		Debug.unityLogger.logEnabled = enabled;
		LoggerClass.IsLogsEnabled = enabled;
		GClass817.StackTraceEnabled(enabled);
	}

	// Token: 0x060037BA RID: 14266 RVA: 0x0019BD15 File Offset: 0x00199F15
	public static bool IsDebugLogEnabled()
	{
		return Debug.unityLogger.logEnabled;
	}

	// Token: 0x060037BB RID: 14267 RVA: 0x0034B158 File Offset: 0x00349358
	public static void StackTraceEnabled(bool enabled)
	{
		Application.SetStackTraceLogType(LogType.Log, enabled ? StackTraceLogType.Full : StackTraceLogType.None);
		Application.SetStackTraceLogType(LogType.Assert, enabled ? StackTraceLogType.Full : StackTraceLogType.None);
		Application.SetStackTraceLogType(LogType.Error, enabled ? StackTraceLogType.Full : StackTraceLogType.None);
		Application.SetStackTraceLogType(LogType.Exception, enabled ? StackTraceLogType.Full : StackTraceLogType.None);
		Application.SetStackTraceLogType(LogType.Warning, enabled ? StackTraceLogType.Full : StackTraceLogType.None);
	}

	// Token: 0x060037BC RID: 14268 RVA: 0x0019BD21 File Offset: 0x00199F21
	public static bool IsStackTraceEnabled()
	{
		return Application.GetStackTraceLogType(LogType.Log) > StackTraceLogType.None;
	}
}
