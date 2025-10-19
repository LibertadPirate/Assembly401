using System;
using System.Collections.Generic;
using Comfort.Common;
using NLog;
using NLog.Config;
using NLog.Targets;

// Token: 0x0200068A RID: 1674
public abstract class GClass814
{
	// Token: 0x060037A8 RID: 14248 RVA: 0x0034AE1C File Offset: 0x0034901C
	public static void smethod_0(string name)
	{
		if (!Singleton<LogConfiguratorAbstractClass>.Instantiated)
		{
			Singleton<LogConfiguratorAbstractClass>.Create(GClass733.Create(false));
		}
		FileTarget fileTarget = new FileTarget(name);
		fileTarget.FileName = "${var:filenamePrefix} FDebug_" + name + ".log";
		fileTarget.Layout = "${date:format=yyyy-MM-dd HH\\:mm\\:ss.fff zzz}|${var:gameVersion}|${level}|${logger}|${message}${all-event-properties:separator=|} ${onexception:${newline}EXCEPTION\\: ${exception:format=tostring}}";
		fileTarget.ForceManaged = true;
		LoggingRule rule = new LoggingRule(name, LogLevel.Info, fileTarget);
		Singleton<LogConfiguratorAbstractClass>.Instance.AddLogger(name, fileTarget, rule);
		GClass814.Class389 value = new GClass814.Class389(name);
		GClass814.Dictionary_0[name] = value;
	}

	// Token: 0x060037A9 RID: 14249 RVA: 0x0019BC43 File Offset: 0x00199E43
	public static GClass814.Class389 smethod_1(string name)
	{
		if (!GClass814.Dictionary_0.ContainsKey(name))
		{
			GClass814.smethod_0(name);
		}
		return GClass814.Dictionary_0[name];
	}

	// Token: 0x060037AA RID: 14250 RVA: 0x0019BC63 File Offset: 0x00199E63
	public static void NLogFormat(string name, string format, params object[] args)
	{
		GClass814.smethod_1(name).LogInfo(format, args);
	}

	// Token: 0x060037AB RID: 14251 RVA: 0x0019BC72 File Offset: 0x00199E72
	public static void NLog(string name, object message)
	{
		GClass814.smethod_1(name).LogInfo(message.ToString(), Array.Empty<object>());
	}

	// Token: 0x060037AC RID: 14252 RVA: 0x0019BC8A File Offset: 0x00199E8A
	public static void LogFormat(string format, params object[] args)
	{
		GClass814.NLogFormat("default", format, args);
	}

	// Token: 0x060037AD RID: 14253 RVA: 0x0019BC98 File Offset: 0x00199E98
	public static void Log(object message)
	{
		GClass814.NLog("default", message);
	}

	// Token: 0x04002BEA RID: 11242
	[NonSerialized]
	public static Dictionary<string, GClass814.Class389> Dictionary_0 = new Dictionary<string, GClass814.Class389>();

	// Token: 0x04002BEB RID: 11243
	[NonSerialized]
	public const string String_0 = "default";

	// Token: 0x02002409 RID: 9225
	public class Class389 : LoggerClass
	{
		// Token: 0x06011308 RID: 70408 RVA: 0x00232C2E File Offset: 0x00230E2E
		public Class389(string name) : base(name, LoggerMode.Add, false)
		{
		}
	}
}
