using System;
using System.Diagnostics;
using FlyingWormConsole3.LiteNetLib;
using UnityEngine;

// Token: 0x02000E0E RID: 3598
public abstract class GClass1475
{
	// Token: 0x06006F37 RID: 28471 RVA: 0x00445830 File Offset: 0x00443A30
	public static void smethod_0(NetLogLevel logLevel, string str, params object[] args)
	{
		object object_ = GClass1475.Object_0;
		lock (object_)
		{
			if (GClass1475.Logger == null)
			{
				UnityEngine.Debug.Log(string.Format(str, args));
			}
			else
			{
				GClass1475.Logger.WriteNet(logLevel, str, args);
			}
		}
	}

	// Token: 0x06006F38 RID: 28472 RVA: 0x001C2269 File Offset: 0x001C0469
	[Conditional("DEBUG_MESSAGES")]
	public static void smethod_1(string str, params object[] args)
	{
		GClass1475.smethod_0(NetLogLevel.Trace, str, args);
	}

	// Token: 0x06006F39 RID: 28473 RVA: 0x001C2273 File Offset: 0x001C0473
	[Conditional("DEBUG_MESSAGES")]
	public static void smethod_2(NetLogLevel level, string str, params object[] args)
	{
		GClass1475.smethod_0(level, str, args);
	}

	// Token: 0x06006F3A RID: 28474 RVA: 0x001C227D File Offset: 0x001C047D
	[Conditional("DEBUG_MESSAGES")]
	[Conditional("DEBUG")]
	public static void smethod_3(string str, params object[] args)
	{
		GClass1475.smethod_0(NetLogLevel.Trace, str, args);
	}

	// Token: 0x06006F3B RID: 28475 RVA: 0x001C2287 File Offset: 0x001C0487
	[Conditional("DEBUG_MESSAGES")]
	[Conditional("DEBUG")]
	public static void smethod_4(NetLogLevel level, string str, params object[] args)
	{
		GClass1475.smethod_0(level, str, args);
	}

	// Token: 0x06006F3C RID: 28476 RVA: 0x001C2291 File Offset: 0x001C0491
	public static void smethod_5(string str, params object[] args)
	{
		GClass1475.smethod_0(NetLogLevel.Error, str, args);
	}

	// Token: 0x04006124 RID: 24868
	public static GInterface142 Logger = null;

	// Token: 0x04006125 RID: 24869
	[NonSerialized]
	public static object Object_0 = new object();
}
