using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000688 RID: 1672
public abstract class GClass812
{
	// Token: 0x0600379F RID: 14239 RVA: 0x0034AD4C File Offset: 0x00348F4C
	public static void LogErrorFormat(string format, params object[] args)
	{
		int hashCode = format.GetHashCode();
		if (!GClass812.HashSet_0.Contains(hashCode))
		{
			Debug.LogErrorFormat(format, args);
			GClass812.HashSet_0.Add(hashCode);
		}
	}

	// Token: 0x060037A0 RID: 14240 RVA: 0x0034AD80 File Offset: 0x00348F80
	public static void LogError(string message)
	{
		int hashCode = message.GetHashCode();
		if (!GClass812.HashSet_0.Contains(hashCode))
		{
			Debug.LogError(message);
			GClass812.HashSet_0.Add(hashCode);
		}
	}

	// Token: 0x060037A1 RID: 14241 RVA: 0x0034ADB4 File Offset: 0x00348FB4
	public static void LogWarningFormat(string format, params object[] args)
	{
		int hashCode = format.GetHashCode();
		if (!GClass812.HashSet_0.Contains(hashCode))
		{
			Debug.LogWarningFormat(format, args);
			GClass812.HashSet_0.Add(hashCode);
		}
	}

	// Token: 0x060037A2 RID: 14242 RVA: 0x0034ADE8 File Offset: 0x00348FE8
	public static void LogWarning(string message)
	{
		int hashCode = message.GetHashCode();
		if (!GClass812.HashSet_0.Contains(hashCode))
		{
			Debug.LogWarning(message);
			GClass812.HashSet_0.Add(hashCode);
		}
	}

	// Token: 0x04002BE9 RID: 11241
	[NonSerialized]
	public static HashSet<int> HashSet_0 = new HashSet<int>();
}
