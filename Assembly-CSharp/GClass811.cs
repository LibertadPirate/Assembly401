using System;
using System.Diagnostics;
using UnityEngine;

// Token: 0x02000687 RID: 1671
public abstract class GClass811
{
	// Token: 0x06003799 RID: 14233 RVA: 0x0019BBB8 File Offset: 0x00199DB8
	[Conditional("UNITY_EDITOR")]
	public static void LogFormat(string format, params object[] args)
	{
	}

	// Token: 0x0600379A RID: 14234 RVA: 0x0019BBBA File Offset: 0x00199DBA
	[Conditional("UNITY_EDITOR")]
	public static void Log(object message)
	{
		GClass811.smethod_0(LogType.Log, message, "orange");
	}

	// Token: 0x0600379B RID: 14235 RVA: 0x0019BBC8 File Offset: 0x00199DC8
	[Conditional("UNITY_EDITOR")]
	public static void LogError(object message)
	{
		GClass811.smethod_0(LogType.Error, message, "orange");
	}

	// Token: 0x0600379C RID: 14236 RVA: 0x0019BBD6 File Offset: 0x00199DD6
	[Conditional("UNITY_EDITOR")]
	public static void LogRed(object message)
	{
		GClass811.smethod_0(LogType.Log, message, "red");
	}

	// Token: 0x0600379D RID: 14237 RVA: 0x0019BBE4 File Offset: 0x00199DE4
	[Conditional("UNITY_EDITOR")]
	public static void LogGreen(object message)
	{
		GClass811.smethod_0(LogType.Log, message, "green");
	}

	// Token: 0x0600379E RID: 14238 RVA: 0x0019BBF2 File Offset: 0x00199DF2
	public static void smethod_0(LogType logType, object message, string color)
	{
		UnityEngine.Debug.unityLogger.Log(logType, string.Format("[{0}]<color={1}><b>!!!!!!!!!!!!!</b></color> {2}", Time.frameCount, color, message));
	}

	// Token: 0x04002BE5 RID: 11237
	[NonSerialized]
	public const string String_0 = "orange";

	// Token: 0x04002BE6 RID: 11238
	[NonSerialized]
	public const string String_1 = "red";

	// Token: 0x04002BE7 RID: 11239
	[NonSerialized]
	public const string String_2 = "green";

	// Token: 0x04002BE8 RID: 11240
	[NonSerialized]
	public const string String_3 = "[{0}]<color={1}><b>!!!!!!!!!!!!!</b></color> {2}";
}
