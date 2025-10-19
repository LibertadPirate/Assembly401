using System;
using UnityEngine;

// Token: 0x02001596 RID: 5526
public abstract class GClass2634
{
	// Token: 0x0600AEDE RID: 44766 RVA: 0x0050DA94 File Offset: 0x0050BC94
	public static string GetFullExceptionMessage(Exception exception)
	{
		if (exception == null)
		{
			return string.Empty;
		}
		string text = exception.Message;
		Exception innerException = exception.InnerException;
		int num = 1;
		while (innerException != null && num < 5)
		{
			text += string.Format("\n  Inner Exception {0}: {1}", num, innerException.Message);
			innerException = innerException.InnerException;
			num++;
		}
		return text;
	}

	// Token: 0x0600AEDF RID: 44767 RVA: 0x0050DAEC File Offset: 0x0050BCEC
	public static void LogExceptionWithFullStackTrace(Exception exception, string context = "")
	{
		string arg = (!string.IsNullOrEmpty(context)) ? (context + ": " + GClass2634.GetFullExceptionMessage(exception)) : GClass2634.GetFullExceptionMessage(exception);
		Debug.LogError(string.Format("{0}\nFull Stack Trace:\n{1}", arg, exception));
	}
}
