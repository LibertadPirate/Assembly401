using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using NLog;
using NLog.Config;
using NLog.Targets;

// Token: 0x020005D7 RID: 1495
[Serializable]
public class LoggingRuleConfig
{
	// Token: 0x060030E2 RID: 12514 RVA: 0x00334C94 File Offset: 0x00332E94
	public LoggingRuleConfig(LoggingRule loggingRule)
	{
		this.LogPattern = loggingRule.LoggerNamePattern;
		this.LoggingLevelConfigs = new LoggingLevelConfig[LogLevel.AllLoggingLevels.Count<LogLevel>()];
		int num = 0;
		foreach (LogLevel logLevel in LogLevel.AllLoggingLevels)
		{
			this.LoggingLevelConfigs[num++] = new LoggingLevelConfig
			{
				Name = logLevel.Name,
				IsEnabled = loggingRule.IsLoggingEnabledForLevel(logLevel)
			};
		}
		this.Targets = LoggingRuleConfig.smethod_0<string>(loggingRule.Targets.Select(new Func<NLog.Targets.Target, string>(LoggingRuleConfig.Class414.class414_0.method_0)), ", ");
		this.IsFinal = loggingRule.Final;
	}

	// Token: 0x060030E3 RID: 12515 RVA: 0x00334D74 File Offset: 0x00332F74
	public void Apply(LoggingRule loggingRule)
	{
		foreach (LoggingLevelConfig loggingLevelConfig in this.LoggingLevelConfigs)
		{
			if (loggingLevelConfig.IsEnabled)
			{
				loggingRule.EnableLoggingForLevel(LogLevel.FromString(loggingLevelConfig.Name));
			}
			else
			{
				loggingRule.DisableLoggingForLevel(LogLevel.FromString(loggingLevelConfig.Name));
			}
		}
	}

	// Token: 0x060030E4 RID: 12516 RVA: 0x0019726C File Offset: 0x0019546C
	public static string smethod_0<T>(IEnumerable<T> enumerable, string separator = "")
	{
		return string.Join(separator, enumerable.Cast<object>().Select(new Func<object, string>(LoggingRuleConfig.Class415<T>.class415_0.method_0)).ToArray<string>());
	}

	// Token: 0x04002690 RID: 9872
	public string LogPattern;

	// Token: 0x04002691 RID: 9873
	public LoggingLevelConfig[] LoggingLevelConfigs;

	// Token: 0x04002692 RID: 9874
	public string Targets;

	// Token: 0x04002693 RID: 9875
	public bool IsFinal;

	// Token: 0x020023AF RID: 9135
	[CompilerGenerated]
	[Serializable]
	public class Class414
	{
		// Token: 0x060111C0 RID: 70080 RVA: 0x00231D60 File Offset: 0x0022FF60
		public string method_0(NLog.Targets.Target x)
		{
			return x.Name;
		}

		// Token: 0x0400D4FE RID: 54526
		public static readonly LoggingRuleConfig.Class414 class414_0 = new LoggingRuleConfig.Class414();

		// Token: 0x0400D4FF RID: 54527
		public static Func<NLog.Targets.Target, string> func_0;
	}

	// Token: 0x020023B0 RID: 9136
	[CompilerGenerated]
	[Serializable]
	public class Class415<T>
	{
		// Token: 0x060111C3 RID: 70083 RVA: 0x00231D7C File Offset: 0x0022FF7C
		public string method_0(object x)
		{
			return x.ToString();
		}

		// Token: 0x0400D500 RID: 54528
		public static readonly LoggingRuleConfig.Class415<T> class415_0 = new LoggingRuleConfig.Class415<T>();

		// Token: 0x0400D501 RID: 54529
		public static Func<object, string> func_0;
	}
}
