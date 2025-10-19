using System;
using AnimationEventSystem;

namespace EFT
{
	// Token: 0x02001136 RID: 4406
	public interface IDropBackPackEvents
	{
		// Token: 0x140001E5 RID: 485
		// (add) Token: 0x0600897D RID: 35197
		// (remove) Token: 0x0600897E RID: 35198
		event Action<IAnimatorEventParameter> OnBackpackDropEvent;
	}
}
