using System;
using AnimationEventSystem;

namespace EFT
{
	// Token: 0x02001138 RID: 4408
	public interface ILeftHandInteractionEvents
	{
		// Token: 0x140001EA RID: 490
		// (add) Token: 0x0600898C RID: 35212
		// (remove) Token: 0x0600898D RID: 35213
		event Action<IAnimatorEventParameter> OnTakeEvent;

		// Token: 0x140001EB RID: 491
		// (add) Token: 0x0600898E RID: 35214
		// (remove) Token: 0x0600898F RID: 35215
		event Action<IAnimatorEventParameter> OnRemoveEvent;

		// Token: 0x140001EC RID: 492
		// (add) Token: 0x06008990 RID: 35216
		// (remove) Token: 0x06008991 RID: 35217
		event Action<IAnimatorEventParameter> OnActionStartedEvent;

		// Token: 0x140001ED RID: 493
		// (add) Token: 0x06008992 RID: 35218
		// (remove) Token: 0x06008993 RID: 35219
		event Action<IAnimatorEventParameter> OnActionEndedEvent;
	}
}
