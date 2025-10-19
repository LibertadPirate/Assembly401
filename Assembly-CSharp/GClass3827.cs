using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001F54 RID: 8020
public class GClass3827 : CustomYieldInstruction
{
	// Token: 0x17002979 RID: 10617
	// (get) Token: 0x0600F75F RID: 63327 RVA: 0x0021ED35 File Offset: 0x0021CF35
	public override bool keepWaiting
	{
		get
		{
			return CanvasUpdateRegistry.IsRebuildingLayout();
		}
	}
}
