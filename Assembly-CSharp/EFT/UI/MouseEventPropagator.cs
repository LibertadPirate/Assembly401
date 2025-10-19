using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001F3B RID: 7995
	[UsedImplicitly]
	[DisallowMultipleComponent]
	public class MouseEventPropagator : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerUpHandler, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
	{
		// Token: 0x0600F66D RID: 63085 RVA: 0x0021E0A2 File Offset: 0x0021C2A2
		public void OnPointerClick(PointerEventData eventData)
		{
			this.method_0<IPointerClickHandler>(eventData, ExecuteEvents.pointerClickHandler);
		}

		// Token: 0x0600F66E RID: 63086 RVA: 0x0021E0B0 File Offset: 0x0021C2B0
		public void OnPointerUp(PointerEventData eventData)
		{
			this.method_0<IPointerUpHandler>(eventData, ExecuteEvents.pointerUpHandler);
		}

		// Token: 0x0600F66F RID: 63087 RVA: 0x0021E0BE File Offset: 0x0021C2BE
		public void OnPointerDown(PointerEventData eventData)
		{
			this.method_0<IPointerDownHandler>(eventData, ExecuteEvents.pointerDownHandler);
		}

		// Token: 0x0600F670 RID: 63088 RVA: 0x0021E0CC File Offset: 0x0021C2CC
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.method_0<IPointerEnterHandler>(eventData, ExecuteEvents.pointerEnterHandler);
		}

		// Token: 0x0600F671 RID: 63089 RVA: 0x0021E0DA File Offset: 0x0021C2DA
		public void OnPointerExit(PointerEventData eventData)
		{
			this.method_0<IPointerExitHandler>(eventData, ExecuteEvents.pointerExitHandler);
		}

		// Token: 0x0600F672 RID: 63090 RVA: 0x0021E0E8 File Offset: 0x0021C2E8
		public void method_0<T>(BaseEventData eventData, ExecuteEvents.EventFunction<T> handler) where T : IEventSystemHandler
		{
			ExecuteEvents.ExecuteHierarchy<T>(base.transform.parent.gameObject, eventData, handler);
		}
	}
}
