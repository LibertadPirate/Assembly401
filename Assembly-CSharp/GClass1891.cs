using System;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000FFD RID: 4093
public abstract class GClass1891
{
	// Token: 0x170012E1 RID: 4833
	// (get) Token: 0x06007F06 RID: 32518 RVA: 0x00472ED0 File Offset: 0x004710D0
	public static float PastTime
	{
		get
		{
			AbstractGame instance = Singleton<AbstractGame>.Instance;
			if (!(instance == null))
			{
				return instance.PastTime;
			}
			return Time.timeSinceLevelLoad;
		}
	}
}
