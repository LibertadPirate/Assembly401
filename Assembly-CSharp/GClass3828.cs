using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001F55 RID: 8021
public class GClass3828 : CustomYieldInstruction
{
	// Token: 0x1700297A RID: 10618
	// (get) Token: 0x0600F761 RID: 63329 RVA: 0x0021ED44 File Offset: 0x0021CF44
	public override bool keepWaiting
	{
		get
		{
			return CanvasUpdateRegistry.IsRebuildingGraphics();
		}
	}
}
