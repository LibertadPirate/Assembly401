using System;
using System.Runtime.CompilerServices;
using System.Threading;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001F34 RID: 7988
	public class HoverTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x14000404 RID: 1028
		// (add) Token: 0x0600F63D RID: 63037 RVA: 0x005EA978 File Offset: 0x005E8B78
		// (remove) Token: 0x0600F63E RID: 63038 RVA: 0x005EA9B0 File Offset: 0x005E8BB0
		public event Action<PointerEventData> OnHoverStart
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

		// Token: 0x14000405 RID: 1029
		// (add) Token: 0x0600F63F RID: 63039 RVA: 0x005EA9E8 File Offset: 0x005E8BE8
		// (remove) Token: 0x0600F640 RID: 63040 RVA: 0x005EAA20 File Offset: 0x005E8C20
		public event Action<PointerEventData> OnHoverEnd
		{
			[CompilerGenerated]
			add
			{
				Action<PointerEventData> action = this.action_1;
				Action<PointerEventData> action2;
				do
				{
					action2 = action;
					Action<PointerEventData> value2 = (Action<PointerEventData>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<PointerEventData>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<PointerEventData> action = this.action_1;
				Action<PointerEventData> action2;
				do
				{
					action2 = action;
					Action<PointerEventData> value2 = (Action<PointerEventData>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<PointerEventData>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600F641 RID: 63041 RVA: 0x0021DEBF File Offset: 0x0021C0BF
		public void Init([CanBeNull] Action<PointerEventData> onHoverStart, [CanBeNull] Action<PointerEventData> onHoverEnd)
		{
			this.action_0 = onHoverStart;
			this.action_1 = onHoverEnd;
		}

		// Token: 0x0600F642 RID: 63042 RVA: 0x0021DECF File Offset: 0x0021C0CF
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			Action<PointerEventData> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(eventData);
		}

		// Token: 0x0600F643 RID: 63043 RVA: 0x0021DEE2 File Offset: 0x0021C0E2
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			Action<PointerEventData> action = this.action_1;
			if (action == null)
			{
				return;
			}
			action(eventData);
		}

		// Token: 0x0400BCE8 RID: 48360
		[CompilerGenerated]
		private Action<PointerEventData> action_0;

		// Token: 0x0400BCE9 RID: 48361
		[CompilerGenerated]
		private Action<PointerEventData> action_1;
	}
}
