using System;
using EFT.InputSystem;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F50 RID: 8016
	public abstract class UIInputNode : InputNode, GInterface488
	{
		// Token: 0x17002977 RID: 10615
		// (get) Token: 0x0600F742 RID: 63298 RVA: 0x005ECD88 File Offset: 0x005EAF88
		public virtual RectTransform RectTransform
		{
			get
			{
				RectTransform result;
				if ((result = this.rectTransform_0) == null)
				{
					result = (this.rectTransform_0 = (RectTransform)base.transform);
				}
				return result;
			}
		}

		// Token: 0x0600F743 RID: 63299 RVA: 0x0021EBD2 File Offset: 0x0021CDD2
		public virtual void Display()
		{
			this.ShowGameObject(false);
		}

		// Token: 0x0600F744 RID: 63300 RVA: 0x0021EBDB File Offset: 0x0021CDDB
		public virtual void Close()
		{
			this.UI.Dispose();
			this.HideGameObject();
		}

		// Token: 0x0600F745 RID: 63301 RVA: 0x0021EBEE File Offset: 0x0021CDEE
		public virtual void ShowGameObject(bool instant = false)
		{
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600F746 RID: 63302 RVA: 0x0021EBFC File Offset: 0x0021CDFC
		public virtual void HideGameObject()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x0600F747 RID: 63303 RVA: 0x0021EC0A File Offset: 0x0021CE0A
		public void CorrectPosition(MarginsStruct margins = default(MarginsStruct))
		{
			if (this && base.transform != null)
			{
				this.RectTransform.CorrectPositionResolution(margins);
			}
		}

		// Token: 0x0600F748 RID: 63304 RVA: 0x0021EC2E File Offset: 0x0021CE2E
		public UIInputNode()
		{
		}

		// Token: 0x0400BD64 RID: 48484
		protected readonly AddViewListClass UI = new AddViewListClass();

		// Token: 0x0400BD65 RID: 48485
		private RectTransform rectTransform_0;
	}
}
