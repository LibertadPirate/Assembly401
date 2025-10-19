using System;
using System.Collections.Generic;
using NLog.Config;
using UnityEngine;

// Token: 0x020005D8 RID: 1496
[CreateAssetMenu]
public class LogConfigurationScriptableObject : ScriptableObject
{
	// Token: 0x060030E5 RID: 12517 RVA: 0x00334DC8 File Offset: 0x00332FC8
	public LoggingConfiguration MergeWith(LoggingConfiguration configuration)
	{
		if (this.RuleConfigs.Count != configuration.LoggingRules.Count)
		{
			this.Reset(configuration);
		}
		for (int i = 0; i < this.RuleConfigs.Count; i++)
		{
			this.RuleConfigs[i].Apply(configuration.LoggingRules[i]);
		}
		return configuration;
	}

	// Token: 0x060030E6 RID: 12518 RVA: 0x00334E28 File Offset: 0x00333028
	public void Reset(LoggingConfiguration configuration)
	{
		this.RuleConfigs.Clear();
		foreach (LoggingRule loggingRule in configuration.LoggingRules)
		{
			this.RuleConfigs.Add(new LoggingRuleConfig(loggingRule));
		}
	}

	// Token: 0x04002694 RID: 9876
	public List<LoggingRuleConfig> RuleConfigs = new List<LoggingRuleConfig>();
}
