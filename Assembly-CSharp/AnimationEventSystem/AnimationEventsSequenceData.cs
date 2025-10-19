using System;
using System.Collections.Generic;

namespace AnimationEventSystem
{
	// Token: 0x02000D82 RID: 3458
	public class AnimationEventsSequenceData
	{
		// Token: 0x06006A2C RID: 27180 RVA: 0x001BEB91 File Offset: 0x001BCD91
		public void AddAnimationEventToDebugQueue(string eventName, int stateShortNameHash, bool conditionPassed)
		{
			if (this.AnimationEventsDebugQueue.Count > 15)
			{
				this.AnimationEventsDebugQueue.Dequeue();
			}
			this.AnimationEventsDebugQueue.Enqueue(new AnimationEventsSequenceData.GStruct142(eventName, stateShortNameHash, conditionPassed));
		}

		// Token: 0x04005D65 RID: 23909
		[NonSerialized]
		public const int MAX_QUEUE_SIZE = 15;

		// Token: 0x04005D66 RID: 23910
		public readonly Queue<AnimationEventsSequenceData.GStruct142> AnimationEventsDebugQueue = new Queue<AnimationEventsSequenceData.GStruct142>(15);

		// Token: 0x0200278E RID: 10126
		public readonly struct GStruct142
		{
			// Token: 0x06011CCD RID: 72909 RVA: 0x0023951D File Offset: 0x0023771D
			public GStruct142(string eventName, int stateHash, bool condsPassed)
			{
				this.EventName = eventName;
				this.StateNameShortHash = stateHash;
				this.ConditionPassed = condsPassed;
			}

			// Token: 0x0400E599 RID: 58777
			public readonly string EventName;

			// Token: 0x0400E59A RID: 58778
			public readonly int StateNameShortHash;

			// Token: 0x0400E59B RID: 58779
			public readonly bool ConditionPassed;
		}
	}
}
