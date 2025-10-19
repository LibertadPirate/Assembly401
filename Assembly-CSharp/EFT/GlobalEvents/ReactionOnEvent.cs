using System;
using System.Collections.Generic;
using Cutscene;

namespace EFT.GlobalEvents
{
	// Token: 0x02001BAD RID: 7085
	[Serializable]
	public class ReactionOnEvent
	{
		// Token: 0x0400A563 RID: 42339
		public List<string> animationBoolNames = new List<string>();

		// Token: 0x0400A564 RID: 42340
		public List<string> animationTriggerNames = new List<string>();

		// Token: 0x0400A565 RID: 42341
		public NPCGlobalEventsReacting.AnimationInt animationInt;

		// Token: 0x0400A566 RID: 42342
		public AnimationTrack lipSyncData = new AnimationTrack();

		// Token: 0x0400A567 RID: 42343
		public bool clearReactionQueue;
	}
}
