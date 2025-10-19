using System;
using System.Collections.Generic;
using UnityEngine;

namespace AnimationEventSystem
{
	// Token: 0x02000D85 RID: 3461
	[Serializable]
	public class EventsCollection
	{
		// Token: 0x06006A3A RID: 27194 RVA: 0x001BEC40 File Offset: 0x001BCE40
		public EventsCollection(IEnumerable<AnimationEvent> animationEvents)
		{
			this._animationEvents = new List<AnimationEvent>(animationEvents);
		}

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06006A3B RID: 27195 RVA: 0x001BEC54 File Offset: 0x001BCE54
		public List<AnimationEvent> AnimationEvents
		{
			get
			{
				return this._animationEvents;
			}
		}

		// Token: 0x06006A3C RID: 27196 RVA: 0x0042D31C File Offset: 0x0042B51C
		public static void smethod_0(EventsCollection eventsCollection)
		{
			float max = 0.9899901f;
			List<AnimationEvent> animationEvents = eventsCollection._animationEvents;
			for (int i = 0; i < animationEvents.Count; i++)
			{
				AnimationEvent animationEvent = animationEvents[i];
				float num = Mathf.Clamp(animationEvent.Time, 0f, max);
				if (Math.Abs(num - animationEvent.Time) >= 1E-45f)
				{
					animationEvent.Time = num;
				}
			}
		}

		// Token: 0x04005D6D RID: 23917
		[SerializeField]
		public List<AnimationEvent> _animationEvents;
	}
}
