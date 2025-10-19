using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace EFT.GlobalEvents
{
	// Token: 0x02001BAB RID: 7083
	public class NPCGlobalEventsReacting : MonoBehaviour
	{
		// Token: 0x14000391 RID: 913
		// (add) Token: 0x0600D6EF RID: 55023 RVA: 0x00577688 File Offset: 0x00575888
		// (remove) Token: 0x0600D6F0 RID: 55024 RVA: 0x005776C0 File Offset: 0x005758C0
		public event Action<int, ReactionOnEvent> OnNeedReactOnEvent
		{
			[CompilerGenerated]
			add
			{
				Action<int, ReactionOnEvent> action = this.action_0;
				Action<int, ReactionOnEvent> action2;
				do
				{
					action2 = action;
					Action<int, ReactionOnEvent> value2 = (Action<int, ReactionOnEvent>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<int, ReactionOnEvent>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<int, ReactionOnEvent> action = this.action_0;
				Action<int, ReactionOnEvent> action2;
				do
				{
					action2 = action;
					Action<int, ReactionOnEvent> value2 = (Action<int, ReactionOnEvent>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<int, ReactionOnEvent>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600D6F1 RID: 55025 RVA: 0x005776F8 File Offset: 0x005758F8
		public void Awake()
		{
			this.dictionary_0.Clear();
			foreach (EventFilterAnimationRelation eventFilterAnimationRelation in this.eventsFilters)
			{
				eventFilterAnimationRelation.eventFilter.OnFilterPassed += this.method_0;
				this.dictionary_0[eventFilterAnimationRelation.eventFilter] = eventFilterAnimationRelation.reaction;
			}
		}

		// Token: 0x0600D6F2 RID: 55026 RVA: 0x0020654B File Offset: 0x0020474B
		public void OnDestroy()
		{
			this.action_0 = null;
		}

		// Token: 0x0600D6F3 RID: 55027 RVA: 0x00206554 File Offset: 0x00204754
		public void method_0(BaseEventFilter filter, GClass3542 passedEvent)
		{
			Action<int, ReactionOnEvent> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(passedEvent.ID, this.dictionary_0[filter]);
		}

		// Token: 0x0400A55E RID: 42334
		[SerializeField]
		private List<EventFilterAnimationRelation> eventsFilters = new List<EventFilterAnimationRelation>();

		// Token: 0x0400A55F RID: 42335
		private Dictionary<BaseEventFilter, ReactionOnEvent> dictionary_0 = new Dictionary<BaseEventFilter, ReactionOnEvent>();

		// Token: 0x0400A560 RID: 42336
		[CompilerGenerated]
		private Action<int, ReactionOnEvent> action_0;

		// Token: 0x02003271 RID: 12913
		[Serializable]
		public class AnimationInt
		{
			// Token: 0x0601445B RID: 83035 RVA: 0x0025480B File Offset: 0x00252A0B
			public int GetValue()
			{
				if (this.randomizeValue)
				{
					return UnityEngine.Random.Range(this.minValue, this.maxValue + 1);
				}
				return this.paramValue;
			}

			// Token: 0x04010F26 RID: 69414
			public string paramName;

			// Token: 0x04010F27 RID: 69415
			public bool randomizeValue;

			// Token: 0x04010F28 RID: 69416
			public int paramValue;

			// Token: 0x04010F29 RID: 69417
			public int minValue;

			// Token: 0x04010F2A RID: 69418
			public int maxValue;
		}
	}
}
