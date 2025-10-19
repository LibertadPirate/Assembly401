using System;
using EFT.GlobalEvents;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001298 RID: 4760
	public class ForceMuteVoIPToggler : MonoBehaviour
	{
		// Token: 0x06009842 RID: 38978 RVA: 0x001DCFBB File Offset: 0x001DB1BB
		public void Awake()
		{
			this._disableVoipEventFilter.OnFilterPassed += this.method_0;
			this._enableVoipEventFilter.OnFilterPassed += this.method_1;
		}

		// Token: 0x06009843 RID: 38979 RVA: 0x001DCFEB File Offset: 0x001DB1EB
		public void method_0(BaseEventFilter filter, GClass3542 passedEvent)
		{
			if (GamePlayerOwner.MyPlayer != null && GamePlayerOwner.MyPlayer.VoipController != null)
			{
				GamePlayerOwner.MyPlayer.VoipController.ForceMuteVoIP(true);
			}
		}

		// Token: 0x06009844 RID: 38980 RVA: 0x001DD016 File Offset: 0x001DB216
		public void method_1(BaseEventFilter filter, GClass3542 passedEvent)
		{
			if (GamePlayerOwner.MyPlayer != null && GamePlayerOwner.MyPlayer.VoipController != null)
			{
				GamePlayerOwner.MyPlayer.VoipController.ForceMuteVoIP(false);
			}
		}

		// Token: 0x04007CBC RID: 31932
		[SerializeField]
		private BaseEventFilter _disableVoipEventFilter;

		// Token: 0x04007CBD RID: 31933
		[SerializeField]
		private BaseEventFilter _enableVoipEventFilter;
	}
}
