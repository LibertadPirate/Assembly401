using System;
using NLog;
using NLog.Config;

// Token: 0x02001221 RID: 4641
public class GClass734 : LogConfiguratorAbstractClass
{
	// Token: 0x060091C3 RID: 37315 RVA: 0x001D9ADD File Offset: 0x001D7CDD
	public static GClass734 Create(bool ignoreErrors = false)
	{
		GClass734 gclass = new GClass734();
		gclass.method_0(ignoreErrors);
		return gclass;
	}

	// Token: 0x060091C4 RID: 37316 RVA: 0x004B26B4 File Offset: 0x004B08B4
	public override LoggingConfiguration Reconfig(LoggingConfiguration configuration)
	{
		if (configuration == null)
		{
			return null;
		}
		configuration.Variables["clientId"].Text = string.Format("export_{0:MM.dd H-mm-ss}", EFTDateTimeClass.UtcNow);
		foreach (LoggingRule loggingRule in configuration.LoggingRules)
		{
			if (loggingRule.Levels.Count == 0)
			{
				loggingRule.EnableLoggingForLevels(LogLevel.Trace, LogLevel.Fatal);
			}
		}
		return configuration;
	}
}
