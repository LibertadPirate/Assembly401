using System;
using UnityEngine;

// Token: 0x020000E4 RID: 228
public class AIDebugSettings : ScriptableObject
{
	// Token: 0x170001B8 RID: 440
	// (get) Token: 0x06000606 RID: 1542 RVA: 0x00179793 File Offset: 0x00177993
	public static AIDebugSettings Instance
	{
		get
		{
			if (!AIDebugSettings.aidebugSettings_0)
			{
				return AIDebugSettings.aidebugSettings_0 = GClass861.Load<AIDebugSettings>("AIDebugSettings");
			}
			return AIDebugSettings.aidebugSettings_0;
		}
	}

	// Token: 0x040005C7 RID: 1479
	private static AIDebugSettings aidebugSettings_0;

	// Token: 0x040005C8 RID: 1480
	public bool CoverPointDrawEnable;

	// Token: 0x040005C9 RID: 1481
	public Texture2D BearingPointIcon;

	// Token: 0x040005CA RID: 1482
	public Texture2D SelectedBearingPointIcon;
}
