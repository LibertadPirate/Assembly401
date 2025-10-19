using System;
using Diz.Binding;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001F3D RID: 7997
	[UsedImplicitly]
	public class OutsideClickDetector : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x1700295A RID: 10586
		// (get) Token: 0x0600F685 RID: 63109 RVA: 0x0021E206 File Offset: 0x0021C406
		public IBindableEvent OnOutsideClick
		{
			get
			{
				return this.bindableEvent_0;
			}
		}

		// Token: 0x0600F686 RID: 63110 RVA: 0x0021E20E File Offset: 0x0021C40E
		[UsedImplicitly]
		public void OnApplicationFocus(bool hasFocus)
		{
			this.bool_0 = false;
			BindableEvent bindableEvent = this.bindableEvent_0;
			if (bindableEvent == null)
			{
				return;
			}
			bindableEvent.Invoke();
		}

		// Token: 0x0600F687 RID: 63111 RVA: 0x0021E227 File Offset: 0x0021C427
		[UsedImplicitly]
		public void Update()
		{
			if ((Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2)) && !this.bool_0)
			{
				this.bindableEvent_0.Invoke();
			}
		}

		// Token: 0x0600F688 RID: 63112 RVA: 0x0021E254 File Offset: 0x0021C454
		[UsedImplicitly]
		public void OnDisable()
		{
			this.bool_0 = false;
		}

		// Token: 0x0600F689 RID: 63113 RVA: 0x0021E25D File Offset: 0x0021C45D
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.bool_0 = true;
		}

		// Token: 0x0600F68A RID: 63114 RVA: 0x0021E266 File Offset: 0x0021C466
		public void OnPointerExit(PointerEventData eventData)
		{
			this.bool_0 = false;
		}

		// Token: 0x0400BD01 RID: 48385
		private bool bool_0;

		// Token: 0x0400BD02 RID: 48386
		private readonly BindableEvent bindableEvent_0 = new BindableEvent();
	}
}
