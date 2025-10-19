using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using CustomPlayerLoopSystem;
using JetBrains.Annotations;
using NLog;
using UnityEngine;

// Token: 0x020005D5 RID: 1493
public abstract class LoggerClass : IDisposable
{
	// Token: 0x17000822 RID: 2082
	// (get) Token: 0x060030C0 RID: 12480 RVA: 0x001970F1 File Offset: 0x001952F1
	// (set) Token: 0x060030C1 RID: 12481 RVA: 0x001970F8 File Offset: 0x001952F8
	public static bool UnityDebugLogsEnabled { get; set; }

	// Token: 0x17000823 RID: 2083
	// (get) Token: 0x060030C2 RID: 12482 RVA: 0x00197100 File Offset: 0x00195300
	public string NLoggerName
	{
		get
		{
			return this.Logger_0.Name;
		}
	}

	// Token: 0x17000824 RID: 2084
	// (get) Token: 0x060030C3 RID: 12483 RVA: 0x0019710D File Offset: 0x0019530D
	// (set) Token: 0x060030C4 RID: 12484 RVA: 0x00197115 File Offset: 0x00195315
	public LoggerMode Mode { get; set; }

	// Token: 0x060030C5 RID: 12485 RVA: 0x0019711E File Offset: 0x0019531E
	public LoggerClass(string loggerName, LoggerMode mode, bool logApplicationMessages = false) : this(LogManager.GetLogger(loggerName), mode, logApplicationMessages)
	{
	}

	// Token: 0x060030C6 RID: 12486 RVA: 0x00334898 File Offset: 0x00332A98
	public LoggerClass(NLog.Logger nLogger, LoggerMode mode, bool logApplicationMessages = false)
	{
		this.Logger_0 = nLogger;
		this.Mode = mode;
		if (mode != LoggerMode.None)
		{
			bool replaceUnityLogger = mode == LoggerMode.Replace;
			this.Class412_0 = new LoggerClass.Class412(this, replaceUnityLogger);
		}
		this.Bool_1 = logApplicationMessages;
		if (this.Bool_1)
		{
			Application.logMessageReceived += this.method_2;
		}
	}

	// Token: 0x060030C7 RID: 12487 RVA: 0x003348FC File Offset: 0x00332AFC
	public virtual void Dispose()
	{
		if (this.Logger_0 == null)
		{
			return;
		}
		if (this.Bool_1)
		{
			Application.logMessageReceived -= this.method_2;
		}
		this.Logger_0 = null;
		LoggerClass.Class412 @class = Interlocked.Exchange<LoggerClass.Class412>(ref this.Class412_0, null);
		if (@class == null)
		{
			return;
		}
		@class.Release();
	}

	// Token: 0x060030C8 RID: 12488 RVA: 0x0019712E File Offset: 0x0019532E
	public bool IsEnabled(LogLevel level)
	{
		return this.Logger_0.IsEnabled(level);
	}

	// Token: 0x060030C9 RID: 12489 RVA: 0x0019713C File Offset: 0x0019533C
	public void Log(LogEventInfo logEvent)
	{
		if (!LoggerClass.IsLogsEnabled)
		{
			return;
		}
		this.Logger_0.Log(logEvent);
		LoggerClass.Class412 class412_ = this.Class412_0;
		if (class412_ == null)
		{
			return;
		}
		class412_.method_0(this.Logger_0.Name, logEvent);
	}

	// Token: 0x060030CA RID: 12490 RVA: 0x0019716E File Offset: 0x0019536E
	[StringFormatMethod("format")]
	public void LogTrace(string format, params object[] args)
	{
		this.Log(LogLevel.Trace, format, args);
	}

	// Token: 0x060030CB RID: 12491 RVA: 0x0019717D File Offset: 0x0019537D
	[StringFormatMethod("format")]
	public void LogDebug(string format, params object[] args)
	{
		this.Log(LogLevel.Debug, format, args);
	}

	// Token: 0x060030CC RID: 12492 RVA: 0x0019718C File Offset: 0x0019538C
	[StringFormatMethod("format")]
	public void LogInfo(string format, params object[] args)
	{
		this.Log(LogLevel.Info, format, args);
	}

	// Token: 0x060030CD RID: 12493 RVA: 0x0019719B File Offset: 0x0019539B
	[StringFormatMethod("format")]
	public void LogInfoWithStackTrace(string format)
	{
		this.Log(LogLevel.Info, format, new object[]
		{
			this.method_0(LogLevel.Info)
		});
	}

	// Token: 0x060030CE RID: 12494 RVA: 0x001971BD File Offset: 0x001953BD
	public string method_0(LogLevel logLevel)
	{
		return "<stack trace turned off>";
	}

	// Token: 0x060030CF RID: 12495 RVA: 0x001971C4 File Offset: 0x001953C4
	[StringFormatMethod("format")]
	public void LogWarn(string format, params object[] args)
	{
		this.Log(LogLevel.Warn, format, args);
	}

	// Token: 0x060030D0 RID: 12496 RVA: 0x001971D3 File Offset: 0x001953D3
	[StringFormatMethod("format")]
	public void LogError(string format, params object[] args)
	{
		if (format.ToLower().Contains("framerate was set"))
		{
			this.Log(LogLevel.Warn, format, args);
			return;
		}
		this.Log(LogLevel.Error, format, args);
	}

	// Token: 0x060030D1 RID: 12497 RVA: 0x00197202 File Offset: 0x00195402
	public void LogException(Exception e)
	{
		if (!LoggerClass.IsLogsEnabled)
		{
			return;
		}
		this.Log(LogLevel.Error, e.ToString(), Array.Empty<object>());
		LoggerClass.Class412 class412_ = this.Class412_0;
		if (class412_ == null)
		{
			return;
		}
		class412_.method_2(e);
	}

	// Token: 0x060030D2 RID: 12498 RVA: 0x00197233 File Offset: 0x00195433
	public virtual void Log(LogLevel logLevel, string format, params object[] args)
	{
		this.Log(format, format, logLevel, args);
	}

	// Token: 0x060030D3 RID: 12499 RVA: 0x00334948 File Offset: 0x00332B48
	public void Log(string nlogFormat, string unityFormat, LogLevel logLevel, params object[] args)
	{
		if (!LoggerClass.IsLogsEnabled)
		{
			return;
		}
		try
		{
			this.Logger_0.Log(logLevel, nlogFormat, args);
			LoggerClass.Class412 class412_ = this.Class412_0;
			if (class412_ != null)
			{
				class412_.method_1(this.Logger_0.Name, logLevel, unityFormat, args);
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x060030D4 RID: 12500 RVA: 0x003349A4 File Offset: 0x00332BA4
	public virtual void LogFormat(LogType logType, string format, params object[] args)
	{
		if (!LoggerClass.IsLogsEnabled)
		{
			return;
		}
		LogLevel level = LoggerClass.ConvertLogTypeToLogLevel(logType);
		if (string.IsNullOrEmpty(format) && args != null && args.Length != 0)
		{
			this.Logger_0.Log(level, LoggerClass.smethod_0(args));
			return;
		}
		this.Logger_0.Log(level, format, args);
	}

	// Token: 0x060030D5 RID: 12501 RVA: 0x003349F0 File Offset: 0x00332BF0
	public static LogLevel ConvertLogTypeToLogLevel(LogType logType)
	{
		LogLevel result;
		switch (logType)
		{
		case LogType.Error:
		case LogType.Exception:
			result = LogLevel.Error;
			break;
		case LogType.Assert:
		case LogType.Warning:
			result = LogLevel.Warn;
			break;
		case LogType.Log:
			result = LogLevel.Info;
			break;
		default:
			result = LogLevel.Error;
			break;
		}
		return result;
	}

	// Token: 0x060030D6 RID: 12502 RVA: 0x00334A38 File Offset: 0x00332C38
	public static string smethod_0(object[] args)
	{
		while (args.Length != 1)
		{
			object[] array = args[1] as object[];
			if (array == null)
			{
				object obj = args[0];
				string str = (obj != null) ? obj.ToString() : null;
				string str2 = "\n";
				object obj2 = args[1];
				return (str + str2 + ((obj2 != null) ? obj2.ToString() : null)).Replace("\n", "| \n");
			}
			args = array;
		}
		return args[0].ToString();
	}

	// Token: 0x060030D7 RID: 12503 RVA: 0x0019723F File Offset: 0x0019543F
	public void method_1(Exception exception)
	{
		this.Logger_0.Error(exception, "");
	}

	// Token: 0x060030D8 RID: 12504 RVA: 0x00334AA0 File Offset: 0x00332CA0
	public void method_2(string message, string stackTrace, LogType logType)
	{
		if (!LoggerClass.IsLogsEnabled)
		{
			return;
		}
		if (stackTrace.Contains("\nEFT.UnityLogger"))
		{
			return;
		}
		if ((logType == LogType.Log && message.StartsWith("no free events for")) || (logType == LogType.Warning && message.StartsWith("The referenced script on this Behaviour")))
		{
			return;
		}
		object[] args = new object[]
		{
			message + "\n" + stackTrace
		};
		this.LogFormat(logType, null, args);
	}

	// Token: 0x060030D9 RID: 12505 RVA: 0x00197252 File Offset: 0x00195452
	public void LogInfoWithColor(string color, string format, params object[] args)
	{
		this.LogInfo(format, args);
	}

	// Token: 0x060030DA RID: 12506 RVA: 0x00334B08 File Offset: 0x00332D08
	public string LogInfoFieldsWithColor(string color, params object[] args)
	{
		string text = this.FormatFields(args);
		this.LogInfo(text, Array.Empty<object>());
		return text;
	}

	// Token: 0x060030DB RID: 12507 RVA: 0x00334B2C File Offset: 0x00332D2C
	public string LogWarnFields(params object[] args)
	{
		if (!this.IsEnabled(LogLevel.Warn))
		{
			return string.Empty;
		}
		string text = this.FormatFields(args);
		this.LogWarn(text, Array.Empty<object>());
		return text;
	}

	// Token: 0x060030DC RID: 12508 RVA: 0x00334B64 File Offset: 0x00332D64
	public string LogTraceFields(params object[] args)
	{
		if (!this.IsEnabled(LogLevel.Trace))
		{
			return string.Empty;
		}
		string text = this.FormatFields(args);
		this.LogTrace(text, Array.Empty<object>());
		return text;
	}

	// Token: 0x060030DD RID: 12509 RVA: 0x00334B9C File Offset: 0x00332D9C
	public string LogInfoFields(params object[] args)
	{
		if (!this.IsEnabled(LogLevel.Info))
		{
			return string.Empty;
		}
		string text = this.FormatFields(args);
		this.LogInfo(text, Array.Empty<object>());
		return text;
	}

	// Token: 0x060030DE RID: 12510 RVA: 0x00334BD4 File Offset: 0x00332DD4
	public string LogErrorFields(params object[] args)
	{
		if (!this.IsEnabled(LogLevel.Error))
		{
			return string.Empty;
		}
		string text = this.FormatFields(args);
		this.LogError(text, Array.Empty<object>());
		return text;
	}

	// Token: 0x060030DF RID: 12511 RVA: 0x00334C0C File Offset: 0x00332E0C
	public string FormatFields(params object[] args)
	{
		this.StringBuilder_0.Length = 0;
		for (int i = 0; i < args.Length; i += 2)
		{
			object obj = args[i];
			object obj2 = args[i + 1];
			if (obj != null)
			{
				this.StringBuilder_0.Append(obj);
				this.StringBuilder_0.Append(":");
			}
			if (obj2 != null)
			{
				this.StringBuilder_0.Append(obj2);
				if (i < args.Length - 2)
				{
					this.StringBuilder_0.Append(", ");
				}
			}
		}
		return this.StringBuilder_0.ToString();
	}

	// Token: 0x04002687 RID: 9863
	[CompilerGenerated]
	[NonSerialized]
	public static bool Bool_0;

	// Token: 0x04002688 RID: 9864
	public static bool IsLogsEnabled = true;

	// Token: 0x04002689 RID: 9865
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400268A RID: 9866
	[NonSerialized]
	public NLog.Logger Logger_0;

	// Token: 0x0400268B RID: 9867
	[NonSerialized]
	public LoggerClass.Class412 Class412_0;

	// Token: 0x0400268C RID: 9868
	[CompilerGenerated]
	[NonSerialized]
	public LoggerMode LoggerMode_0;

	// Token: 0x0400268D RID: 9869
	[NonSerialized]
	public StringBuilder StringBuilder_0 = new StringBuilder();

	// Token: 0x020023AE RID: 9134
	public class Class412 : ILogHandler
	{
		// Token: 0x17002CF8 RID: 11512
		// (get) Token: 0x060111B5 RID: 70069 RVA: 0x00231CAC File Offset: 0x0022FEAC
		public static int Int32_0
		{
			get
			{
				return FrameCounter.CurrentFrame;
			}
		}

		// Token: 0x060111B6 RID: 70070 RVA: 0x00231CB3 File Offset: 0x0022FEB3
		public Class412(LoggerClass parent, bool replaceUnityLogger)
		{
			this.LoggerClass = parent;
			this.IlogHandler_0 = Debug.unityLogger.logHandler;
			if (replaceUnityLogger)
			{
				Debug.unityLogger.logHandler = this;
			}
		}

		// Token: 0x060111B7 RID: 70071 RVA: 0x00231CEC File Offset: 0x0022FEEC
		public void Release()
		{
			if (this.LoggerClass == null)
			{
				return;
			}
			this.LoggerClass = null;
			if (Debug.unityLogger.logHandler == this)
			{
				Debug.unityLogger.logHandler = this.IlogHandler_0;
			}
			this.IlogHandler_0 = null;
		}

		// Token: 0x060111B8 RID: 70072 RVA: 0x00650278 File Offset: 0x0064E478
		public void method_0(string loggerName, LogEventInfo logEvent)
		{
			string format = logEvent.Properties.Aggregate(logEvent.Message, new Func<string, KeyValuePair<object, object>, string>(LoggerClass.Class412.Class413.class413_0.method_0));
			this.method_1(loggerName, logEvent.Level, format, logEvent.Parameters ?? this.Object_0);
		}

		// Token: 0x060111B9 RID: 70073 RVA: 0x006502D4 File Offset: 0x0064E4D4
		[StringFormatMethod("format")]
		public void method_1(string loggerName, LogLevel logLevel, string format, object[] args)
		{
			if (!(logLevel == LogLevel.Off) && this.LoggerClass.Logger_0.IsEnabled(logLevel))
			{
				LogType logType;
				if (logLevel < LogLevel.Warn)
				{
					logType = LogType.Log;
				}
				else if (logLevel == LogLevel.Warn)
				{
					logType = LogType.Warning;
				}
				else
				{
					logType = LogType.Error;
				}
				this.method_3(loggerName, logType, format, args);
				return;
			}
		}

		// Token: 0x060111BA RID: 70074 RVA: 0x00231D22 File Offset: 0x0022FF22
		public void method_2(Exception exception)
		{
			this.IlogHandler_0.LogException(exception, null);
		}

		// Token: 0x060111BB RID: 70075 RVA: 0x00650334 File Offset: 0x0064E534
		[StringFormatMethod("format")]
		public void method_3(string loggerName, LogType logType, string format, object[] args)
		{
			if (format != null && (logType == LogType.Error && (format.Contains("out of bound or host has been already removed") || format.Contains("invoked wrong io operation and will be deleted"))))
			{
				if (this.Int_0 > 100)
				{
					return;
				}
				this.Int_0++;
			}
			if (LoggerClass.UnityDebugLogsEnabled && (logType == LogType.Exception || logType == LogType.Error))
			{
				string format2 = "[<b>" + loggerName + "</b>] " + format;
				this.IlogHandler_0.LogFormat(logType, null, format2, args);
			}
		}

		// Token: 0x060111BC RID: 70076 RVA: 0x006503B0 File Offset: 0x0064E5B0
		[StringFormatMethod("format")]
		public void LogFormat(LogType logType, UnityEngine.Object context, string format, params object[] args)
		{
			if (logType == LogType.Error && format != null && (logType == LogType.Error && (format.Contains("out of bound or host has been already removed") || format.Contains("invoked wrong io operation and will be deleted"))))
			{
				if (this.Int_0 > 100)
				{
					return;
				}
				this.Int_0++;
			}
			this.LoggerClass.LogFormat(logType, format, args);
			if (LoggerClass.UnityDebugLogsEnabled && (logType == LogType.Exception || logType == LogType.Error))
			{
				string text = string.Format("[{0}] {1}", LoggerClass.Class412.Int32_0, format);
				if (args.Length == 0)
				{
					this.IlogHandler_0.LogFormat(logType, context, "{0}", new object[]
					{
						text
					});
					return;
				}
				this.IlogHandler_0.LogFormat(logType, context, text, args);
			}
		}

		// Token: 0x060111BD RID: 70077 RVA: 0x00231D31 File Offset: 0x0022FF31
		public void LogException(Exception exception, UnityEngine.Object context)
		{
			this.LoggerClass.method_1(exception);
			this.IlogHandler_0.LogException(exception, context);
		}

		// Token: 0x0400D4FA RID: 54522
		[NonSerialized]
		public object[] Object_0 = new object[0];

		// Token: 0x0400D4FB RID: 54523
		[NonSerialized]
		public LoggerClass LoggerClass;

		// Token: 0x0400D4FC RID: 54524
		[NonSerialized]
		public ILogHandler IlogHandler_0;

		// Token: 0x0400D4FD RID: 54525
		[NonSerialized]
		public int Int_0;

		// Token: 0x02003930 RID: 14640
		[CompilerGenerated]
		[Serializable]
		public class Class413
		{
			// Token: 0x060159FC RID: 88572 RVA: 0x0072121C File Offset: 0x0071F41C
			public string method_0(string current, KeyValuePair<object, object> prop)
			{
				string[] array = new string[5];
				array[0] = current;
				array[1] = " ";
				int num = 2;
				object key = prop.Key;
				array[num] = ((key != null) ? key.ToString() : null);
				array[3] = "=";
				int num2 = 4;
				object value = prop.Value;
				array[num2] = ((value != null) ? value.ToString() : null);
				return string.Concat(array);
			}

			// Token: 0x04012685 RID: 75397
			public static readonly LoggerClass.Class412.Class413 class413_0 = new LoggerClass.Class412.Class413();

			// Token: 0x04012686 RID: 75398
			public static Func<string, KeyValuePair<object, object>, string> func_0;
		}
	}
}
