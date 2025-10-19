using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B91 RID: 7057
	public abstract class BaseEventFilter : MonoBehaviour
	{
		// Token: 0x14000390 RID: 912
		// (add) Token: 0x0600D663 RID: 54883 RVA: 0x005772F8 File Offset: 0x005754F8
		// (remove) Token: 0x0600D664 RID: 54884 RVA: 0x00577330 File Offset: 0x00575530
		public event Action<BaseEventFilter, GClass3542> OnFilterPassed
		{
			[CompilerGenerated]
			add
			{
				Action<BaseEventFilter, GClass3542> action = this.action_0;
				Action<BaseEventFilter, GClass3542> action2;
				do
				{
					action2 = action;
					Action<BaseEventFilter, GClass3542> value2 = (Action<BaseEventFilter, GClass3542>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<BaseEventFilter, GClass3542>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<BaseEventFilter, GClass3542> action = this.action_0;
				Action<BaseEventFilter, GClass3542> action2;
				do
				{
					action2 = action;
					Action<BaseEventFilter, GClass3542> value2 = (Action<BaseEventFilter, GClass3542>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<BaseEventFilter, GClass3542>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600D665 RID: 54885 RVA: 0x00205ED7 File Offset: 0x002040D7
		public void Awake()
		{
			GlobalEventHandlerClass.OnEventInvoked += this.method_0;
		}

		// Token: 0x0600D666 RID: 54886 RVA: 0x00205EEA File Offset: 0x002040EA
		public void OnDestroy()
		{
			GlobalEventHandlerClass.OnEventInvoked -= this.method_0;
			this.action_0 = null;
		}

		// Token: 0x0600D667 RID: 54887 RVA: 0x00205F04 File Offset: 0x00204104
		public void method_0(GClass3542 invokedEvent)
		{
			if (this.IsFilterPassed(invokedEvent))
			{
				Action<BaseEventFilter, GClass3542> action = this.action_0;
				if (action == null)
				{
					return;
				}
				action(this, invokedEvent);
			}
		}

		// Token: 0x0600D668 RID: 54888
		public abstract bool IsFilterPassed(GClass3542 eventToFilter);

		// Token: 0x0600D669 RID: 54889 RVA: 0x00205F21 File Offset: 0x00204121
		public BaseEventFilter()
		{
		}

		// Token: 0x0400A52E RID: 42286
		[CompilerGenerated]
		private Action<BaseEventFilter, GClass3542> action_0;
	}
}
