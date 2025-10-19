using System;
using AnimationEventSystem;

// Token: 0x02000D83 RID: 3459
public interface GInterface137 : IStateBehaviour
{
	// Token: 0x17000F10 RID: 3856
	// (get) Token: 0x06006A2E RID: 27182
	// (set) Token: 0x06006A2F RID: 27183
	AnimationEventsContainer EventsContainer { get; set; }

	// Token: 0x17000F11 RID: 3857
	// (get) Token: 0x06006A30 RID: 27184
	int FullNameHash { get; }
}
