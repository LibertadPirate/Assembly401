using System;
using UnityEngine;

// Token: 0x02000DA5 RID: 3493
public abstract class GClass1465
{
	// Token: 0x06006B61 RID: 27489 RVA: 0x001BFA88 File Offset: 0x001BDC88
	public static void Log(string message, GClass1465.GDelegate45 logger, bool logInEditMode = false)
	{
		if (!logInEditMode && !Application.isPlaying)
		{
			return;
		}
		if (GClass1465.logged)
		{
			return;
		}
		if (logger != null)
		{
			logger(message);
		}
		GClass1465.logged = true;
	}

	// Token: 0x06006B62 RID: 27490 RVA: 0x001BFAAD File Offset: 0x001BDCAD
	public static void Log(string message, Transform context, bool logInEditMode = false)
	{
		if (!logInEditMode && !Application.isPlaying)
		{
			return;
		}
		if (GClass1465.logged)
		{
			return;
		}
		Debug.LogWarning(message, context);
		GClass1465.logged = true;
	}

	// Token: 0x04005E16 RID: 24086
	public static bool logged;

	// Token: 0x0200279C RID: 10140
	// (Invoke) Token: 0x06011CFD RID: 72957
	public delegate void GDelegate45(string message);
}
