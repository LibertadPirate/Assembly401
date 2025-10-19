using System;
using AnimationEventSystem;

namespace EFT
{
	// Token: 0x02001133 RID: 4403
	public interface IBipodToggleEvents
	{
		// Token: 0x140001DF RID: 479
		// (add) Token: 0x0600896A RID: 35178
		// (remove) Token: 0x0600896B RID: 35179
		event Action<IAnimatorEventParameter> OnBipodToggleEvent;
	}
}
