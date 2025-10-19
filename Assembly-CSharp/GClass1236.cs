using System;
using Koenigz.PerfectCulling.EFT;
using UnityEngine;

// Token: 0x02000BE0 RID: 3040
public abstract class GClass1236
{
	// Token: 0x06005E9C RID: 24220 RVA: 0x001B73F7 File Offset: 0x001B55F7
	public static bool NotBatchedByWindowsManager(Renderer rend)
	{
		return PerfectCullingMaterialSettings.Instance.IgnoreBatchedWindowsFilter || !WindowsManager.IsManagedByWindowsManager(rend);
	}
}
