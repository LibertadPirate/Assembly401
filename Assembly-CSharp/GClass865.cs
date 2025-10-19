using System;
using System.Diagnostics;
using UnityEngine;

// Token: 0x020006C6 RID: 1734
public abstract class GClass865
{
	// Token: 0x06003998 RID: 14744 RVA: 0x0019D860 File Offset: 0x0019BA60
	public static void Log(string message)
	{
		UnityEngine.Debug.LogError(message);
	}

	// Token: 0x06003999 RID: 14745 RVA: 0x00350B80 File Offset: 0x0034ED80
	public static void LogTrace(uint deepLimit = 6U)
	{
		try
		{
			StackTrace stackTrace = new StackTrace();
			string text = string.Empty;
			deepLimit = (uint)(((ulong)deepLimit > (ulong)((long)stackTrace.FrameCount)) ? stackTrace.FrameCount : ((int)deepLimit));
			int num = 0;
			while ((long)num < (long)((ulong)deepLimit))
			{
				text = text + stackTrace.GetFrame(num).GetMethod().Name + ".";
				num++;
			}
			UnityEngine.Debug.LogError(text ?? "");
		}
		catch
		{
			UnityEngine.Debug.LogError("Methods not found");
		}
	}
}
