using System;
using UnityEngine;

// Token: 0x020005DB RID: 1499
public class LoggingSettings : ScriptableObject
{
	// Token: 0x17000827 RID: 2087
	// (get) Token: 0x060030FC RID: 12540 RVA: 0x001973D0 File Offset: 0x001955D0
	public static LoggingSettings Instance
	{
		get
		{
			LoggingSettings result;
			if ((result = LoggingSettings.loggingSettings_0) == null)
			{
				result = (LoggingSettings.loggingSettings_0 = GClass861.Load<LoggingSettings>("LoggingSettings"));
			}
			return result;
		}
	}

	// Token: 0x0400269E RID: 9886
	private static LoggingSettings loggingSettings_0;

	// Token: 0x0400269F RID: 9887
	public bool AILogging;
}
