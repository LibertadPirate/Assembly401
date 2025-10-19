using System;
using Microsoft.Extensions.Logging;
using NLog;

// Token: 0x02001096 RID: 4246
public abstract class GClass2069
{
	// Token: 0x060084B2 RID: 33970 RVA: 0x004893C4 File Offset: 0x004875C4
	public static NLog.LogLevel ToNLogLevel(this Microsoft.Extensions.Logging.LogLevel logLevel)
	{
		switch (logLevel)
		{
		case Microsoft.Extensions.Logging.LogLevel.Trace:
			return NLog.LogLevel.Trace;
		case Microsoft.Extensions.Logging.LogLevel.Debug:
			return NLog.LogLevel.Debug;
		case Microsoft.Extensions.Logging.LogLevel.Information:
			return NLog.LogLevel.Info;
		case Microsoft.Extensions.Logging.LogLevel.Warning:
			return NLog.LogLevel.Warn;
		case Microsoft.Extensions.Logging.LogLevel.Error:
			return NLog.LogLevel.Error;
		case Microsoft.Extensions.Logging.LogLevel.Critical:
			return NLog.LogLevel.Fatal;
		default:
			return NLog.LogLevel.Off;
		}
	}
}
