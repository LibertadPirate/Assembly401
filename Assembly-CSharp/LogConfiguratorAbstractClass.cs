using System;
using System.IO;
using System.Runtime.CompilerServices;
using NLog;
using NLog.Config;
using NLog.Targets;
using UnityEngine;

// Token: 0x020005D9 RID: 1497
public abstract class LogConfiguratorAbstractClass
{
	// Token: 0x060030E8 RID: 12520 RVA: 0x00334E8C File Offset: 0x0033308C
	public void method_0(bool ignoreErrors = false)
	{
		this.IgnoreErrors = ignoreErrors;
		this.LogsDir = Application.dataPath + "/../Logs";
		if (!Directory.Exists(this.LogsDir))
		{
			Directory.CreateDirectory(this.LogsDir);
		}
		LoggingConfiguration loggingConfiguration = LogConfiguratorAbstractClass.Load(ignoreErrors);
		if (loggingConfiguration == null)
		{
			return;
		}
		LogManager.Configuration = this.Reconfig(loggingConfiguration);
		LogManager.ConfigurationChanged += this.method_2;
		LogManager.ConfigurationReloaded += this.method_3;
	}

	// Token: 0x17000825 RID: 2085
	// (get) Token: 0x060030E9 RID: 12521 RVA: 0x001972B6 File Offset: 0x001954B6
	// (set) Token: 0x060030EA RID: 12522 RVA: 0x001972BE File Offset: 0x001954BE
	public string LogsDir { get; set; }

	// Token: 0x17000826 RID: 2086
	// (get) Token: 0x060030EB RID: 12523 RVA: 0x001972C7 File Offset: 0x001954C7
	// (set) Token: 0x060030EC RID: 12524 RVA: 0x001972CF File Offset: 0x001954CF
	public bool IgnoreErrors { get; set; }

	// Token: 0x060030ED RID: 12525 RVA: 0x001972D8 File Offset: 0x001954D8
	public void Shutdown()
	{
		Debug.Log("Shutdown()");
		LogManager.ConfigurationChanged -= this.method_2;
		LogManager.ConfigurationReloaded -= this.method_3;
		LogManager.Flush();
		LogManager.Configuration = null;
		LogManager.Shutdown();
	}

	// Token: 0x060030EE RID: 12526 RVA: 0x00197316 File Offset: 0x00195516
	public void ReconfigExistingLoggers()
	{
		LogManager.Configuration.Reload();
		this.method_1();
	}

	// Token: 0x060030EF RID: 12527
	public abstract LoggingConfiguration Reconfig(LoggingConfiguration configuration);

	// Token: 0x060030F0 RID: 12528 RVA: 0x00197329 File Offset: 0x00195529
	public void method_1()
	{
		this.Reconfig(LogManager.Configuration);
		LogManager.ReconfigExistingLoggers();
	}

	// Token: 0x060030F1 RID: 12529 RVA: 0x0019733C File Offset: 0x0019553C
	public void method_2(object sender, LoggingConfigurationChangedEventArgs e)
	{
		this.method_1();
	}

	// Token: 0x060030F2 RID: 12530 RVA: 0x00197344 File Offset: 0x00195544
	public void method_3(object sender, LoggingConfigurationReloadedEventArgs e)
	{
		if (e.Succeeded)
		{
			this.method_1();
		}
	}

	// Token: 0x060030F3 RID: 12531 RVA: 0x00334F08 File Offset: 0x00333108
	public static LoggingConfiguration Load(bool ignoreErrors)
	{
		string text = Application.dataPath + "/../NLog/NLog.config";
		if (File.Exists(text))
		{
			return new XmlLoggingConfiguration(text, ignoreErrors)
			{
				AutoReload = false
			};
		}
		if (ignoreErrors)
		{
			return null;
		}
		throw new FileNotFoundException("Can't find configuration file:" + text);
	}

	// Token: 0x060030F4 RID: 12532 RVA: 0x00197354 File Offset: 0x00195554
	public static LoggingConfiguration GetConfiguration()
	{
		return LogManager.Configuration;
	}

	// Token: 0x060030F5 RID: 12533 RVA: 0x0019735B File Offset: 0x0019555B
	public void AddLogger(string name, FileTarget target, LoggingRule rule)
	{
		LoggingConfiguration configuration = LogManager.Configuration;
		configuration.AddTarget(name, target);
		configuration.LoggingRules.Add(rule);
		this.ReconfigExistingLoggers();
	}

	// Token: 0x060030F6 RID: 12534 RVA: 0x0019737B File Offset: 0x0019557B
	public LogConfiguratorAbstractClass()
	{
	}

	// Token: 0x04002695 RID: 9877
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x04002696 RID: 9878
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
