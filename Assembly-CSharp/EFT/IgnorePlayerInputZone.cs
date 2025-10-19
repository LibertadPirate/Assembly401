using System;
using EFT.GlobalEvents;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001299 RID: 4761
	public class IgnorePlayerInputZone : MonoBehaviour
	{
		// Token: 0x06009846 RID: 38982 RVA: 0x001DD049 File Offset: 0x001DB249
		public void Awake()
		{
			this._setIgnoreInputFilter.OnFilterPassed += this.method_0;
			this._giveInputBackFilter.OnFilterPassed += this.method_1;
		}

		// Token: 0x06009847 RID: 38983 RVA: 0x001DD079 File Offset: 0x001DB279
		public void method_0(BaseEventFilter filter, GClass3542 passedEvent)
		{
			if (this.canRotateHead)
			{
				GamePlayerOwner.SetIgnoreInputInNPCDialog(true);
				return;
			}
			GamePlayerOwner.SetIgnoreInput(true);
		}

		// Token: 0x06009848 RID: 38984 RVA: 0x001DD090 File Offset: 0x001DB290
		public void method_1(BaseEventFilter filter, GClass3542 passedEvent)
		{
			if (this.canRotateHead)
			{
				GamePlayerOwner.SetIgnoreInputInNPCDialog(false);
				return;
			}
			GamePlayerOwner.SetIgnoreInput(false);
		}

		// Token: 0x04007CBE RID: 31934
		[SerializeField]
		private BaseEventFilter _setIgnoreInputFilter;

		// Token: 0x04007CBF RID: 31935
		[SerializeField]
		private BaseEventFilter _giveInputBackFilter;

		// Token: 0x04007CC0 RID: 31936
		[SerializeField]
		private bool canRotateHead = true;
	}
}
