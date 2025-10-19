using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E4D RID: 7757
	public class ScrollWithEventTrigger : MonoBehaviour, IScrollHandler, IEventSystemHandler
	{
		// Token: 0x0600EEC9 RID: 61129 RVA: 0x005CC2B0 File Offset: 0x005CA4B0
		public void OnScroll(PointerEventData eventData)
		{
			if (this.scrollRect == null)
			{
				Debug.LogError("ScrollRect is null on " + base.gameObject.name);
				return;
			}
			float y = eventData.scrollDelta.y;
			this.scrollRect.verticalNormalizedPosition += y * this.scrollSensitivity;
		}

		// Token: 0x0400B592 RID: 46482
		[SerializeField]
		private ScrollRect scrollRect;

		// Token: 0x0400B593 RID: 46483
		[SerializeField]
		private float scrollSensitivity = 0.1f;
	}
}
