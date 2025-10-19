using System;
using AnimationEventSystem;

namespace EFT
{
	// Token: 0x0200113B RID: 4411
	public interface IVaultingSoundsEvents
	{
		// Token: 0x140001F6 RID: 502
		// (add) Token: 0x060089AE RID: 35246
		// (remove) Token: 0x060089AF RID: 35247
		event Action<IAnimatorEventParameter> OnStartEvent;

		// Token: 0x140001F7 RID: 503
		// (add) Token: 0x060089B0 RID: 35248
		// (remove) Token: 0x060089B1 RID: 35249
		event Action<IAnimatorEventParameter> OnEndEvent;

		// Token: 0x140001F8 RID: 504
		// (add) Token: 0x060089B2 RID: 35250
		// (remove) Token: 0x060089B3 RID: 35251
		event Action<IAnimatorEventParameter> OnGrabEvent;

		// Token: 0x140001F9 RID: 505
		// (add) Token: 0x060089B4 RID: 35252
		// (remove) Token: 0x060089B5 RID: 35253
		event Action<IAnimatorEventParameter> OnSlideEvent;
	}
}
