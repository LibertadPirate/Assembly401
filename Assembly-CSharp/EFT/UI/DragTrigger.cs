using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001F31 RID: 7985
	public class DragTrigger : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
	{
		// Token: 0x14000401 RID: 1025
		// (add) Token: 0x0600F622 RID: 63010 RVA: 0x005EA5B0 File Offset: 0x005E87B0
		// (remove) Token: 0x0600F623 RID: 63011 RVA: 0x005EA5E8 File Offset: 0x005E87E8
		public event Action<PointerEventData> onDrag;

		// Token: 0x14000402 RID: 1026
		// (add) Token: 0x0600F624 RID: 63012 RVA: 0x005EA620 File Offset: 0x005E8820
		// (remove) Token: 0x0600F625 RID: 63013 RVA: 0x005EA658 File Offset: 0x005E8858
		public event Action<PointerEventData> onBeginDrag;

		// Token: 0x14000403 RID: 1027
		// (add) Token: 0x0600F626 RID: 63014 RVA: 0x005EA690 File Offset: 0x005E8890
		// (remove) Token: 0x0600F627 RID: 63015 RVA: 0x005EA6C8 File Offset: 0x005E88C8
		public event Action<PointerEventData> onEndDrag;

		// Token: 0x0600F628 RID: 63016 RVA: 0x0021DD51 File Offset: 0x0021BF51
		public virtual void OnDrag([NotNull] PointerEventData eventData)
		{
			Action<PointerEventData> action = this.onDrag;
			if (action == null)
			{
				return;
			}
			action(eventData);
		}

		// Token: 0x0600F629 RID: 63017 RVA: 0x0021DD64 File Offset: 0x0021BF64
		public virtual void OnBeginDrag([NotNull] PointerEventData eventData)
		{
			Action<PointerEventData> action = this.onBeginDrag;
			if (action == null)
			{
				return;
			}
			action(eventData);
		}

		// Token: 0x0600F62A RID: 63018 RVA: 0x0021DD77 File Offset: 0x0021BF77
		public virtual void OnEndDrag([NotNull] PointerEventData eventData)
		{
			Action<PointerEventData> action = this.onEndDrag;
			if (action == null)
			{
				return;
			}
			action(eventData);
		}
	}
}
