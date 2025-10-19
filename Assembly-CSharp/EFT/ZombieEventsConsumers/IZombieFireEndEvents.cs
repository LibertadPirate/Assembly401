using System;
using AnimationEventSystem;

namespace EFT.ZombieEventsConsumers
{
	// Token: 0x02001678 RID: 5752
	public interface IZombieFireEndEvents
	{
		// Token: 0x140002EB RID: 747
		// (add) Token: 0x0600B665 RID: 46693
		// (remove) Token: 0x0600B666 RID: 46694
		event Action<IAnimatorEventParameter> OnZombieFireEndEvent;
	}
}
