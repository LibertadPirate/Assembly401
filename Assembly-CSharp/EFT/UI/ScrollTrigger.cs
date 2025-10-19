using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001F41 RID: 8001
	public class ScrollTrigger : MonoBehaviour, IScrollHandler, IEventSystemHandler
	{
		// Token: 0x14000406 RID: 1030
		// (add) Token: 0x0600F6B7 RID: 63159 RVA: 0x005EBAB4 File Offset: 0x005E9CB4
		// (remove) Token: 0x0600F6B8 RID: 63160 RVA: 0x005EBAEC File Offset: 0x005E9CEC
		public event Action<PointerEventData> OnOnScroll
		{
			[CompilerGenerated]
			add
			{
				Action<PointerEventData> action = this.action_0;
				Action<PointerEventData> action2;
				do
				{
					action2 = action;
					Action<PointerEventData> value2 = (Action<PointerEventData>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<PointerEventData>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<PointerEventData> action = this.action_0;
				Action<PointerEventData> action2;
				do
				{
					action2 = action;
					Action<PointerEventData> value2 = (Action<PointerEventData>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<PointerEventData>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600F6B9 RID: 63161 RVA: 0x0021E3D8 File Offset: 0x0021C5D8
		public void OnScroll(PointerEventData eventData)
		{
			Action<PointerEventData> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(eventData);
		}

		// Token: 0x0400BD21 RID: 48417
		[CompilerGenerated]
		private Action<PointerEventData> action_0;
	}
}
