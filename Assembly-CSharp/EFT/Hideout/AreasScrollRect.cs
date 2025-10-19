using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.Hideout
{
	// Token: 0x02001418 RID: 5144
	public class AreasScrollRect : ScrollRect
	{
		// Token: 0x0600A54D RID: 42317 RVA: 0x001E5BC1 File Offset: 0x001E3DC1
		public void ResetDrag()
		{
			this.bool_0 = true;
		}

		// Token: 0x0600A54E RID: 42318 RVA: 0x001E5BCA File Offset: 0x001E3DCA
		public override void OnInitializePotentialDrag(PointerEventData eventData)
		{
			this.bool_0 = false;
			base.OnInitializePotentialDrag(eventData);
		}

		// Token: 0x0600A54F RID: 42319 RVA: 0x001E5BDA File Offset: 0x001E3DDA
		public override void OnBeginDrag(PointerEventData eventData)
		{
			this.bool_0 = false;
			base.OnBeginDrag(eventData);
			this.OnStartDrag.Invoke();
		}

		// Token: 0x0600A550 RID: 42320 RVA: 0x001E5BF5 File Offset: 0x001E3DF5
		public override void OnDrag(PointerEventData eventData)
		{
			if (this.bool_0)
			{
				return;
			}
			base.OnDrag(eventData);
		}

		// Token: 0x0600A551 RID: 42321 RVA: 0x001E5C07 File Offset: 0x001E3E07
		public override void OnEndDrag(PointerEventData eventData)
		{
			if (this.bool_0)
			{
				return;
			}
			base.OnEndDrag(eventData);
		}

		// Token: 0x040085CF RID: 34255
		private bool bool_0;

		// Token: 0x040085D0 RID: 34256
		public readonly UnityEvent OnStartDrag = new UnityEvent();
	}
}
