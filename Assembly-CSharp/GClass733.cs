using System;
using NLog;
using NLog.Config;

// Token: 0x02001220 RID: 4640
public class GClass733 : LogConfiguratorAbstractClass
{
	// Token: 0x060091C0 RID: 37312 RVA: 0x001D9AC7 File Offset: 0x001D7CC7
	public static GClass733 Create(bool ignoreErrors = false)
	{
		GClass733 gclass = new GClass733();
		gclass.method_0(ignoreErrors);
		return gclass;
	}

	// Token: 0x060091C1 RID: 37313 RVA: 0x004B24E0 File Offset: 0x004B06E0
	public override LoggingConfiguration Reconfig(LoggingConfiguration configuration)
	{
		if (configuration == null)
		{
			return null;
		}
		configuration.Variables["clientId"].Text = string.Format("{0:yyyy.MM.dd H-mm-ss} {1}", EFTDateTimeClass.UtcNow, "0.16.9.0.40087").Replace(" ", "_");
		configuration.Variables["gameVersion"].Text = "0.16.9.0.40087";
		foreach (LoggingRule loggingRule in configuration.LoggingRules)
		{
			string loggerNamePattern = loggingRule.LoggerNamePattern;
			if (loggerNamePattern == null)
			{
				goto IL_8A;
			}
			string text;
			if ((text = loggerNamePattern.ToLower()) == null)
			{
				goto IL_8A;
			}
			IL_90:
			string a = text;
			if (a == "application")
			{
				loggingRule.SetLoggingLevels(LogLevel.Debug, LogLevel.Fatal);
				continue;
			}
			if (a == "backend")
			{
				loggingRule.SetLoggingLevels(LogLevel.Info, LogLevel.Fatal);
				continue;
			}
			if (a == "backend_queue")
			{
				loggingRule.SetLoggingLevels(LogLevel.Info, LogLevel.Fatal);
				continue;
			}
			if (a == "push-notifications")
			{
				loggingRule.SetLoggingLevels(LogLevel.Info, LogLevel.Fatal);
				continue;
			}
			if (a == "spatial-audio")
			{
				loggingRule.SetLoggingLevels(LogLevel.Info, LogLevel.Fatal);
				continue;
			}
			if (a == "network-connection")
			{
				loggingRule.SetLoggingLevels(LogLevel.Info, LogLevel.Fatal);
				continue;
			}
			if (a == "network-messages")
			{
				loggingRule.SetLoggingLevels(LogLevel.Info, LogLevel.Fatal);
				continue;
			}
			if (loggingRule.Levels.Count > 0)
			{
				loggingRule.SetLoggingLevels(LogLevel.Error, LogLevel.Fatal);
				continue;
			}
			continue;
			IL_8A:
			text = "";
			goto IL_90;
		}
		return configuration;
	}
}
