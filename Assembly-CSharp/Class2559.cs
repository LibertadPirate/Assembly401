using System;
using JetBrains.Annotations;

// Token: 0x02001BDF RID: 7135
public abstract class Class2559
{
	// Token: 0x0600D867 RID: 55399 RVA: 0x002074BE File Offset: 0x002056BE
	public static T smethod_0<T>([CanBeNull] this T result, [CanBeNull] SpawnSystemClass.Class408 logger, [CanBeNull] string operationName = null)
	{
		operationName += ((result == null) ? " failed" : "succeed");
		if (logger != null)
		{
			logger.LogInfo(operationName, Array.Empty<object>());
		}
		return result;
	}
}
