using System;
using AnimationEventSystem;

namespace EFT.ZombieEventsConsumers
{
	// Token: 0x02001676 RID: 5750
	public interface IZombieFireBulletEvents
	{
		// Token: 0x140002E9 RID: 745
		// (add) Token: 0x0600B65F RID: 46687
		// (remove) Token: 0x0600B660 RID: 46688
		event Action<IAnimatorEventParameter> OnZombieFireBulletEvent;
	}
}
