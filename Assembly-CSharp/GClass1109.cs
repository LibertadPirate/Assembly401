using System;
using System.Diagnostics;
using Audio;

// Token: 0x02000A3C RID: 2620
public abstract class GClass1109
{
	// Token: 0x060054C4 RID: 21700 RVA: 0x001B0B47 File Offset: 0x001AED47
	[Conditional("UNITY_EDITOR")]
	public static void Log(string moduleName, EAudioLogLevel level, string message)
	{
		GClass1108.Create(moduleName).Log(level, message);
	}

	// Token: 0x060054C5 RID: 21701 RVA: 0x001B0B56 File Offset: 0x001AED56
	[Conditional("UNITY_EDITOR")]
	public static void SetLogLevel(string moduleName, EAudioLogLevel level)
	{
		GClass1108.Create(moduleName).SetLogLevel(level);
	}
}
