using System;
using System.Collections.Generic;
using Comfort.Common;
using NLog;
using UnityEngine;

// Token: 0x02000F56 RID: 3926
public class GClass719 : LoggerClass
{
	// Token: 0x06007AF1 RID: 31473 RVA: 0x004662CC File Offset: 0x004644CC
	public static void Setup(LoggerMode mode, bool logApplicationMessages = true)
	{
		if (Singleton<GClass719>.Instantiated)
		{
			Singleton<GClass719>.Release(Singleton<GClass719>.Instance);
		}
		Singleton<GClass719>.Create(new GClass719(mode, logApplicationMessages));
		LogManager.Flush();
		foreach (KeyValuePair<LogType, StackTraceLogType> keyValuePair in GClass719.Dictionary_0)
		{
			GClass719.Dictionary_1[keyValuePair.Key] = Application.GetStackTraceLogType(keyValuePair.Key);
			Application.SetStackTraceLogType(keyValuePair.Key, keyValuePair.Value);
		}
		Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, "{0} is configured", new object[]
		{
			"CILog"
		});
	}

	// Token: 0x06007AF2 RID: 31474 RVA: 0x001CA4E0 File Offset: 0x001C86E0
	public GClass719(LoggerMode mode, bool logApplicationMessages) : base("CI", mode, logApplicationMessages)
	{
	}

	// Token: 0x06007AF3 RID: 31475 RVA: 0x00466388 File Offset: 0x00464588
	public static void Release()
	{
		if (Singleton<GClass719>.Instantiated)
		{
			Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, "{0} was reset", new object[]
			{
				"CILog"
			});
			GClass719 instance = Singleton<GClass719>.Instance;
			Singleton<GClass719>.Release(instance);
			LogManager.Flush();
			instance.Dispose();
			foreach (KeyValuePair<LogType, StackTraceLogType> keyValuePair in GClass719.Dictionary_1)
			{
				Application.SetStackTraceLogType(keyValuePair.Key, keyValuePair.Value);
			}
		}
	}

	// Token: 0x06007AF4 RID: 31476 RVA: 0x00466420 File Offset: 0x00464620
	public override void LogFormat(LogType logType, string format, params object[] args)
	{
		if (args.Length != 0)
		{
			string text = args[0].ToString();
			for (int i = 0; i < this.String_1.Length; i++)
			{
				string value = this.String_1[i];
				if (text.Contains(value))
				{
					return;
				}
			}
		}
		if (logType == LogType.Assert || logType == LogType.Error || logType == LogType.Exception)
		{
			format = "[ERROR] " + format;
		}
		base.LogFormat(logType, format, args);
	}

	// Token: 0x04006740 RID: 26432
	[NonSerialized]
	public const string String_0 = "CI";

	// Token: 0x04006741 RID: 26433
	[NonSerialized]
	public string[] String_1 = new string[0];

	// Token: 0x04006742 RID: 26434
	[NonSerialized]
	public static Dictionary<LogType, StackTraceLogType> Dictionary_0 = new Dictionary<LogType, StackTraceLogType>
	{
		{
			LogType.Assert,
			StackTraceLogType.Full
		},
		{
			LogType.Error,
			StackTraceLogType.Full
		},
		{
			LogType.Exception,
			StackTraceLogType.Full
		},
		{
			LogType.Warning,
			StackTraceLogType.None
		},
		{
			LogType.Log,
			StackTraceLogType.None
		}
	};

	// Token: 0x04006743 RID: 26435
	[NonSerialized]
	public static Dictionary<LogType, StackTraceLogType> Dictionary_1 = new Dictionary<LogType, StackTraceLogType>();
}
