using System;
using UnityEngine;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B94 RID: 7060
	public class PlayerInteractionWithBufferZoneEventFilter : BaseEventFilter
	{
		// Token: 0x0600D66E RID: 54894 RVA: 0x00577404 File Offset: 0x00575604
		public override bool IsFilterPassed(GClass3542 eventToFilter)
		{
			GClass3562 gclass = eventToFilter as GClass3562;
			return gclass != null && gclass.InteractState == this._neededState;
		}

		// Token: 0x0400A533 RID: 42291
		[SerializeField]
		private GClass3562.EInteractState _neededState;
	}
}
