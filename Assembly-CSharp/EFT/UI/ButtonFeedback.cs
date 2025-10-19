using System;
using Comfort.Common;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001D97 RID: 7575
	public class ButtonFeedback : InteractableElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
	{
		// Token: 0x0600E7FD RID: 59389 RVA: 0x00212927 File Offset: 0x00210B27
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.PointerEnterHandler();
		}

		// Token: 0x0600E7FE RID: 59390 RVA: 0x0021292F File Offset: 0x00210B2F
		public virtual void PointerEnterHandler()
		{
			if (!this.Interactable)
			{
				return;
			}
			if (this._onPointerEnterSound && Singleton<GUISounds>.Instantiated)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.ButtonOver);
			}
			GClass3746.SetCursor(ECursorType.Hover);
		}

		// Token: 0x0600E7FF RID: 59391 RVA: 0x0021295A File Offset: 0x00210B5A
		public void OnPointerExit(PointerEventData eventData)
		{
			this.PointerExitHandler();
		}

		// Token: 0x0600E800 RID: 59392 RVA: 0x00212962 File Offset: 0x00210B62
		public virtual void PointerExitHandler()
		{
			if (!this.Interactable)
			{
				return;
			}
			GClass3746.SetCursor(ECursorType.Idle);
		}

		// Token: 0x0600E801 RID: 59393 RVA: 0x00212973 File Offset: 0x00210B73
		public virtual void OnPointerClick([NotNull] PointerEventData eventData)
		{
			if (!this.Interactable)
			{
				return;
			}
			if (this._onPointerClickSound && Singleton<GUISounds>.Instantiated)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.ButtonClick);
			}
			GClass3746.SetCursor(ECursorType.Idle);
		}

		// Token: 0x0600E802 RID: 59394 RVA: 0x0021299E File Offset: 0x00210B9E
		public void OnPointerDown(PointerEventData eventData)
		{
		}

		// Token: 0x0600E803 RID: 59395 RVA: 0x002129A0 File Offset: 0x00210BA0
		public void OnPointerUp(PointerEventData eventData)
		{
		}

		// Token: 0x0400AFB4 RID: 44980
		[SerializeField]
		private bool _onPointerEnterSound = true;

		// Token: 0x0400AFB5 RID: 44981
		[SerializeField]
		private bool _onPointerClickSound = true;
	}
}
