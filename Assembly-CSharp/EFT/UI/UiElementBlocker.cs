using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F4C RID: 8012
	public class UiElementBlocker : MonoBehaviour
	{
		// Token: 0x17002973 RID: 10611
		// (get) Token: 0x0600F72E RID: 63278 RVA: 0x0021EAC8 File Offset: 0x0021CCC8
		public Transform Container
		{
			get
			{
				return this.Group.transform;
			}
		}

		// Token: 0x0600F72F RID: 63279 RVA: 0x0021EAD5 File Offset: 0x0021CCD5
		public void StartBlock()
		{
			this.StartBlock(null);
		}

		// Token: 0x0600F730 RID: 63280 RVA: 0x0021EADE File Offset: 0x0021CCDE
		public void SetBlock(bool block, string reasonKey = null)
		{
			if (block)
			{
				this.StartBlock(reasonKey);
				return;
			}
			this.RemoveBlock();
		}

		// Token: 0x0600F731 RID: 63281 RVA: 0x005EC96C File Offset: 0x005EAB6C
		public void StartBlock(string reason)
		{
			this.Group.SetUnlockStatus(false, true);
			if (this.Graphic != null)
			{
				this.Graphic.enabled = true;
			}
			if (this.Tooltip != null)
			{
				this.Tooltip.enabled = !string.IsNullOrEmpty(reason);
				this.Tooltip.SetMessageText(reason, false);
			}
		}

		// Token: 0x0600F732 RID: 63282 RVA: 0x005EC9D0 File Offset: 0x005EABD0
		public void RemoveBlock()
		{
			this.Group.SetUnlockStatus(true, true);
			if (this.Graphic != null)
			{
				this.Graphic.enabled = false;
			}
			if (this.Tooltip != null)
			{
				this.Tooltip.enabled = false;
			}
		}

		// Token: 0x0400BD56 RID: 48470
		[SerializeField]
		private CanvasGroup Group;

		// Token: 0x0400BD57 RID: 48471
		[SerializeField]
		private Graphic Graphic;

		// Token: 0x0400BD58 RID: 48472
		[SerializeField]
		private HoverTooltipArea Tooltip;
	}
}
