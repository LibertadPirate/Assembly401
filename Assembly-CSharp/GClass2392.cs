using System;
using UnityEngine;

// Token: 0x02001327 RID: 4903
public abstract class GClass2392
{
	// Token: 0x06009D7E RID: 40318 RVA: 0x004D98B0 File Offset: 0x004D7AB0
	public static FullScreenMode ToFullScreenMode(this int fullscreenMode)
	{
		FullScreenMode result;
		if (fullscreenMode != 0)
		{
			if (fullscreenMode != 2)
			{
				result = FullScreenMode.FullScreenWindow;
			}
			else
			{
				result = FullScreenMode.Windowed;
			}
		}
		else
		{
			result = FullScreenMode.ExclusiveFullScreen;
		}
		return result;
	}

	// Token: 0x06009D7F RID: 40319 RVA: 0x004D98D0 File Offset: 0x004D7AD0
	public static int ToInt(this FullScreenMode mode)
	{
		int result;
		if (mode != FullScreenMode.ExclusiveFullScreen)
		{
			if (mode != FullScreenMode.Windowed)
			{
				result = 1;
			}
			else
			{
				result = 2;
			}
		}
		else
		{
			result = 0;
		}
		return result;
	}
}
