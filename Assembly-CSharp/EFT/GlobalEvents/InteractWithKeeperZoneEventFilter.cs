using System;
using UnityEngine;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B93 RID: 7059
	public class InteractWithKeeperZoneEventFilter : BaseEventFilter
	{
		// Token: 0x0600D66C RID: 54892 RVA: 0x005773D0 File Offset: 0x005755D0
		public override bool IsFilterPassed(GClass3542 eventToFilter)
		{
			GClass3555 gclass = eventToFilter as GClass3555;
			return gclass != null && gclass.InteractingPlayer.IsYourPlayer && gclass.InteractState == this._neededState;
		}

		// Token: 0x0400A532 RID: 42290
		[SerializeField]
		private GClass3555.EInteractState _neededState;
	}
}
