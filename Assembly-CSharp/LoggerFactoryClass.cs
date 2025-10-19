using System;
using Microsoft.Extensions.Logging;
using NLog;

// Token: 0x020012FA RID: 4858
public class LoggerFactoryClass : ILoggerFactory
{
	// Token: 0x17001737 RID: 5943
	// (get) Token: 0x06009C53 RID: 40019 RVA: 0x001DFB14 File Offset: 0x001DDD14
	public string CategoryName
	{
		get
		{
			return "FilesChecker";
		}
	}

	// Token: 0x06009C54 RID: 40020 RVA: 0x001DFB1B File Offset: 0x001DDD1B
	public Microsoft.Extensions.Logging.ILogger CreateLogger(string categoryName)
	{
		return new LoggerFactoryClass.Class401(categoryName);
	}

	// Token: 0x06009C55 RID: 40021 RVA: 0x001DFB23 File Offset: 0x001DDD23
	public ILogger<T> CreateLogger<T>()
	{
		return new LoggerFactoryClass.Class402<T>(this.CategoryName);
	}

	// Token: 0x02002CB0 RID: 11440
	public class Class402<T> : LoggerFactoryClass.Class401, ILogger<T>, Microsoft.Extensions.Logging.ILogger
	{
		// Token: 0x0601319A RID: 78234 RVA: 0x00247857 File Offset: 0x00245A57
		public Class402(string categoryName = null) : base(categoryName ?? "T")
		{
		}
	}

	// Token: 0x02002CB1 RID: 11441
	public class Class401 : LoggerClass, Microsoft.Extensions.Logging.ILogger
	{
		// Token: 0x0601319B RID: 78235 RVA: 0x00247869 File Offset: 0x00245A69
		public Class401(string categoryName) : base(categoryName, LoggerMode.Add, false)
		{
		}

		// Token: 0x0601319C RID: 78236 RVA: 0x006B28CC File Offset: 0x006B0ACC
		public void Log<TState>(Microsoft.Extensions.Logging.LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
		{
			NLog.LogLevel level = logLevel.ToNLogLevel();
			if (!base.IsEnabled(level))
			{
				return;
			}
			LogEventInfo logEvent = new LogEventInfo
			{
				Level = level,
				Exception = exception,
				Message = ((formatter != null) ? formatter(state, exception) : state.ToString())
			};
			base.Log(logEvent);
		}

		// Token: 0x0601319D RID: 78237 RVA: 0x006B292C File Offset: 0x006B0B2C
		public bool IsEnabled(Microsoft.Extensions.Logging.LogLevel logLevel)
		{
			NLog.LogLevel level = logLevel.ToNLogLevel();
			return base.IsEnabled(level);
		}

		// Token: 0x0601319E RID: 78238 RVA: 0x00247874 File Offset: 0x00245A74
		public IDisposable BeginScope<TState>(TState state)
		{
			return LoggerFactoryClass.Class401.Class1814.Instance;
		}

		// Token: 0x02003A7A RID: 14970
		public class Class1814 : IDisposable
		{
			// Token: 0x060160D3 RID: 90323 RVA: 0x0026917C File Offset: 0x0026737C
			public void Dispose()
			{
			}

			// Token: 0x04012B38 RID: 76600
			public static readonly LoggerFactoryClass.Class401.Class1814 Instance = new LoggerFactoryClass.Class401.Class1814();
		}
	}
}
