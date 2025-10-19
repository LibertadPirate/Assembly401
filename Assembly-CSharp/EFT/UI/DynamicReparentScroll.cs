using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F02 RID: 7938
	public class DynamicReparentScroll : DynamicScroll
	{
		// Token: 0x0600F413 RID: 62483 RVA: 0x0021C3AF File Offset: 0x0021A5AF
		public override void Enable(DynamicScrollElement scrollElement, EArrangement arrangement)
		{
			base.Enable(scrollElement, arrangement);
			scrollElement.transform.SetParent(this._originalContainer);
		}

		// Token: 0x0600F414 RID: 62484 RVA: 0x0021C3CA File Offset: 0x0021A5CA
		public override void Disable(DynamicScrollElement scrollElement, EArrangement arrangement)
		{
			base.Disable(scrollElement, arrangement);
			scrollElement.transform.SetParent(this._temporaryContainer);
		}

		// Token: 0x0400BB00 RID: 47872
		[SerializeField]
		private RectTransform _temporaryContainer;

		// Token: 0x0400BB01 RID: 47873
		[SerializeField]
		private RectTransform _originalContainer;
	}
}
