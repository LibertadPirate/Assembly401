using System;
using EFT.Interactive;
using UnityEngine;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B92 RID: 7058
	public class DoorInteractingEventFilter : BaseEventFilter
	{
		// Token: 0x0600D66A RID: 54890 RVA: 0x00577368 File Offset: 0x00575568
		public override bool IsFilterPassed(GClass3542 eventToFilter)
		{
			GClass3550 gclass = eventToFilter as GClass3550;
			if (gclass == null || !(this._doorForTracking != null) || !(gclass.Door.Id == this._doorForTracking.Id))
			{
				return false;
			}
			EDoorState doorState = gclass.Door.DoorState;
			if (doorState != EDoorState.Shut)
			{
				return doorState == EDoorState.Open && this._doorOpened;
			}
			return this._doorClosed;
		}

		// Token: 0x0400A52F RID: 42287
		[SerializeField]
		private Door _doorForTracking;

		// Token: 0x0400A530 RID: 42288
		[SerializeField]
		private bool _doorOpened;

		// Token: 0x0400A531 RID: 42289
		[SerializeField]
		private bool _doorClosed;
	}
}
